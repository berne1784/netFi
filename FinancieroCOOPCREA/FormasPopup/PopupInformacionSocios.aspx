<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupInformacionSocios.aspx.cs" Inherits="FormasPopup_PopupIngresoSocios" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(codigo) {
            window.parent.document.getElementById('hddCod').value = codigo;
            window.parent.document.getElementById('btnOkay11').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel11').click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-10">
                <table width="100%">
                    <tr>
                        <td>
                            <div class="modal-header">
                                <div>
                                    <h2>INFORMACIÓN DEL SOCIO</h2>
                                </div>
                                <div class="TitlebarRight" onclick="cancel();">
                                    <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:TextBox ID="txtCodigoSucursal" runat="server" Width="20px"></asp:TextBox>
                            <asp:TextBox ID="txtCodigoAgencia" runat="server" Width="20px"></asp:TextBox>
                            <asp:TextBox ID="txtCodigoEstado" runat="server" Width="20px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                <div class="modal-content">
                    <table width="100%">
                        <tr>
                            <td>
                                <table style="width: 100%;">
                                    <tr>
                                        <td valign="top">
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>Codigo Socio </td>
                                                    <td>
                                                        <asp:TextBox ID="txtCodigoSocio" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtCodigoSocio_TextChanged"></asp:TextBox>
                                                    </td>
                                                    <td rowspan="2">
                                                        <input id="Hiddeni" type="hidden" />
                                                        <br />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Num. Solicitud </td>
                                                    <td>
                                                        <asp:TextBox ID="txtNumSoli" runat="server" Width="50px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Sucursal</td>
                                                    <td colspan="2">
                                                        <asp:TextBox ID="txtSucursal" runat="server" ReadOnly="True"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Agencia</td>
                                                    <td colspan="2">
                                                        <asp:TextBox ID="txtAgencia" runat="server" ReadOnly="True"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td valign="top">
                                            <table style="width: 100%;">
                                                <tr>
                                                    <th class="etiquetaCabeceraDosTabla" scope="col">
                                                        <asp:Label ID="lblNormalEliminato" runat="server"></asp:Label>
                                                    </th>
                                                </tr>
                                                <tr>
                                                    <th class="etiquetaCabeceraDosTabla" scope="col">Información del Tipo de Persona</th>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td>Clase Persona</td>
                                                                <td>
                                                                    <asp:TextBox ID="txtClasePersona" runat="server" Width="175px" ReadOnly="True"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>Tipo de Persona</td>
                                                                <td>
                                                                    <asp:TextBox ID="txtTipoPersona" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="25px" ReadOnly="True"></asp:TextBox>
                                                                    <asp:DropDownList ID="cmbTipoPersona" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="150px" OnSelectedIndexChanged="cmbTipoPersona_SelectedIndexChanged" Enabled="False">
                                                                    </asp:DropDownList>
                                                                    <asp:Label ID="lblMenTipoPersona" runat="server" ForeColor="#FF6600"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>&nbsp;</td>
                                                                <td>
                                                                    <asp:Label ID="lblCW" runat="server" Visible="False"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="2" align="center" class="etiquetaCabeceraDosTabla">Datos Informativos Aprobación Consejo</td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="2">
                                                                    <table border="1px" width="100%">
                                                                        <tr>
                                                                            <td colspan="2" align="center">

                                                                                <asp:Label ID="Label20" runat="server" Text="INGRESO" Font-Size="8pt" Font-Overline="False"></asp:Label>

                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center" style="width: 200px">
                                                                                <asp:Label ID="Label2" runat="server" Text="Acta: " Font-Size="8pt"></asp:Label>
                                                                                <asp:Label ID="lblActaIngreso" runat="server" Font-Bold="True" Font-Size="10pt" ForeColor="#000066"></asp:Label>
                                                                            </td>
                                                                            <td align="center" style="width: 200px">
                                                                                <asp:Label ID="Label23" runat="server" Text="Fecha: " Font-Size="8pt"></asp:Label>
                                                                                <asp:Label ID="lblFechaIngreso" runat="server" Font-Bold="True" Font-Size="10pt" ForeColor="#000066"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </table>

                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="2">

                                                                    <asp:Label ID="Label21" runat="server" Font-Size="10pt" Text="SALIDA" Visible="False"></asp:Label>
                                                                    <asp:Label ID="Label25" runat="server" Font-Size="9pt" Text="Acta" Visible="False"></asp:Label>
                                                                    <asp:Label ID="lblActaSalida" runat="server" Font-Bold="True" Font-Size="10pt" ForeColor="#000066" Visible="False"></asp:Label>
                                                                    <asp:Label ID="Label27" runat="server" Font-Size="9pt" Text="Fecha" Visible="False"></asp:Label>
                                                                    <asp:Label ID="lblFechaSalida" runat="server" Font-Bold="True" Font-Size="10pt" ForeColor="#000066" Visible="False"></asp:Label>

                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td valign="top">
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td class="etiquetaCabeceraDosTabla">NOMBRES</td>
                                                                <td class="etiquetaCabeceraDosTabla">
                                                                    <asp:TextBox ID="txtEstado" runat="server" ReadOnly="True"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="pnlNatural" runat="server">
                                                            <table style="width: 100%;">
                                                                <tr>
                                                                    <td>Nombres</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtNombres" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>Apellido Pat.</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtApellidoPat" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>Apellido Mat.</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtApellidoMat" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlJuridico" runat="server">
                                                            <table style="width: 100%;">
                                                                <tr>
                                                                    <td>Razon Social</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtRazonSocial" runat="server" Width="200px" ReadOnly="True"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>Fecha Constitucion</td>
                                                                    <td>
                                                                        <cc1:DatePicker ID="txtFechaConst" runat="server" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                        <table width="100%">
                                                            <tr>
                                                                <td align="center">
                                                                    <asp:Button ID="btnDocumentos" runat="server" Text="Digitalización Documentos" CssClass="botonesFormularios" OnClick="btnDocumentos_Click" Width="170px" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td valign="top">
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td class="etiquetaCabeceraDosTabla" colspan="2">IDENTIFICACION</td>
                                                </tr>
                                                <tr>
                                                    <td>Tipo de Id:</td>
                                                    <td>
                                                        <asp:TextBox ID="txtTipoId" runat="server" Width="25px" AutoPostBack="True" ReadOnly="True"></asp:TextBox>
                                                        <asp:DropDownList ID="cmbTipoId" runat="server" Width="150px" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoId_SelectedIndexChanged" Enabled="False">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Numero de Id:</td>
                                                    <td>
                                                        <asp:TextBox ID="txtNumeroId" runat="server" Width="175px" AutoPostBack="True" ReadOnly="True"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Observaciones:</td>
                                                    <td>
                                                        <asp:TextBox ID="txtObservaciones" runat="server" Width="175px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>&nbsp;</td>
                                                    <td>
                                                        <asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>
                                                        <asp:Label ID="lblCP" runat="server" Visible="False"></asp:Label>
                                                        <asp:Label ID="lblNC" runat="server" Visible="False"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>&nbsp;</td>
                                                    <td>&nbsp;</td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="0" Height="730px"
                                    Width="100%" AutoPostBack="True" CssClass="tabs flex flex-wrap col-10" OnActiveTabChanged="TabContainer2_ActiveTabChanged">
                                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS" BackColor="#99A9B3">
                                        <HeaderTemplate>DATOS</HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                                <ContentTemplate>
                                                    <asp:Panel ID="Panel2" runat="server" CssClass="PanelEst">
                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td>
                                                                    <asp:Panel ID="pnlNaturalD" runat="server" CssClass="PanelEst">
                                                                        <fieldset style="width: 1097px">
                                                                            <table width="100%">
                                                                                <tr>
                                                                                    <td>
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>Estado Civil</td>
                                                                                                <td>

                                                                                                    <asp:DropDownList ID="ddlEsCivilSocio" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="90px">
                                                                                                        <asp:ListItem Value="1">Casado(a)</asp:ListItem>
                                                                                                        <asp:ListItem Value="2">Soltero(a)</asp:ListItem>
                                                                                                        <asp:ListItem Value="4">Viudo(a)</asp:ListItem>
                                                                                                        <asp:ListItem Value="3">Divorciado(a)</asp:ListItem>
                                                                                                        <asp:ListItem Value="5">Unión Libre</asp:ListItem>
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                                <td>sexo</td>
                                                                                                <td>
                                                                                                    <asp:RadioButtonList ID="optSexo" runat="server" RepeatDirection="Horizontal">
                                                                                                        <asp:ListItem Selected="True" Value="M">Masculino</asp:ListItem>
                                                                                                        <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                                                                    </asp:RadioButtonList>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label34" runat="server" Text="Apoderado: "></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:CheckBox ID="chkApoderado" runat="server" TextAlign="Left" />

                                                                                                </td>
                                                                                                <td colspan="2">
                                                                                                    <asp:Panel ID="pnlRepre" runat="server">
                                                                                                        <table style="width: 100%;">
                                                                                                            <tr>
                                                                                                                <td>Id</td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtIdApoderado" runat="server"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>Nombre</td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtNomApoderado" runat="server"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                        </table>
                                                                                                    </asp:Panel>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label31" runat="server" Text="Discapacidad: "></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:CheckBox ID="chkDiscapacidad" runat="server" TextAlign="Left" />

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label32" runat="server" Text="Tiene Bono DH: "></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:CheckBox ID="chkTieneBono" runat="server" />

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>Nivel Instruccion</td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtCodigoInstrucion" runat="server" AutoPostBack="True" Width="20px"></asp:TextBox>
                                                                                                    <asp:DropDownList ID="cmbInstruccion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbInstruccion_SelectedIndexChanged" Width="150px">
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                                <td>e-mail:

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>Profesion</td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtCodigoProfecion" runat="server" AutoPostBack="true" Width="20px"></asp:TextBox>
                                                                                                    <asp:DropDownList ID="cmbProfesion" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbProfesion_SelectedIndexChanged" Width="130px">
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label33" runat="server" Text="Obs. Profesión: "></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtObservacionProf" runat="server"></asp:TextBox>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>Lugar de Nacimento:</td>
                                                                                                <td colspan="3">

                                                                                                    <asp:TextBox ID="txtCodigoLugarNac" runat="server" Enabled="false" Width="60px"></asp:TextBox>
                                                                                                    <asp:TextBox ID="txtNombreLugar" runat="server" Enabled="false" Width="300px"></asp:TextBox>
                                                                                                    <input id="hidCodL" type="hidden" /><input id="hidNomL" type="hidden" />
                                                                                                </td>

                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>Fecha de Nacimiento</td>
                                                                                                <td>

                                                                                                    <cc1:DatePicker ID="txtFecha" runat="server" AutoPostBack="True" />

                                                                                                </td>
                                                                                                <td>Asesor de Negocios</td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtCodigoAsesor" runat="server" AutoPostBack="True" Width="30px"></asp:TextBox>
                                                                                                    <asp:DropDownList ID="cmbAsesor" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbAsesor_SelectedIndexChanged" Width="100px">
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td></td>
                                                                                                <td></td>
                                                                                                <td colspan="2">

                                                                                                    <asp:Label ID="lblMenAsesor" runat="server" ForeColor="#FF6600"></asp:Label>

                                                                                                </td>
                                                                                            </tr>


                                                                                        </table>
                                                                                    </td>
                                                                                    <td valign="top">
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>Num Doc Serv Basico</td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtNumDocServBasicos" runat="server"></asp:TextBox>

                                                                                                </td>
                                                                                                <td>Descripción Serv Basico</td>
                                                                                                <td>

                                                                                                    <asp:DropDownList ID="txtDescripcionSerBasicos" runat="server" Width="130px">
                                                                                                        <asp:ListItem>AGUA</asp:ListItem>
                                                                                                        <asp:ListItem>ENERGIA ELECTRICA</asp:ListItem>
                                                                                                        <asp:ListItem>TELEFONO</asp:ListItem>
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>Nucleo Familiar</td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtNucleoFamiliar" runat="server"></asp:TextBox>

                                                                                                </td>
                                                                                                <td>Cargas Familiares</td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtCargasFamiliares" runat="server"></asp:TextBox>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label17" runat="server" Text="Sueldo Promedio Mensual"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtSueldoFamiliar" runat="server"></asp:TextBox>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label6" runat="server" Text="Benef en Caso de Muerte "></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtBenefMuerte" runat="server"></asp:TextBox>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label1" runat="server" Text="Propo. Relacion Comercial"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtProRelaComer" runat="server"></asp:TextBox>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label18" runat="server" Text="Ori del Ingr Econo"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtOriIngEcono" runat="server" Width="20px"></asp:TextBox>
                                                                                                    <asp:DropDownList ID="ddlOriIngEco" runat="server" AutoPostBack="True" OnTextChanged="ddlOriIngEco_TextChanged" Width="100px">
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label3" runat="server" Text="Causal Vinculacion"></asp:Label>

                                                                                                </td>
                                                                                                <td colspan="3">

                                                                                                    <asp:TextBox ID="txtCauVin" runat="server" Height="15px" Width="40px"></asp:TextBox>
                                                                                                    <asp:DropDownList ID="ddlCauVin" runat="server" AutoPostBack="True" CssClass="auto-style59" OnTextChanged="ddlCauVin_TextChanged" Width="390px">
                                                                                                    </asp:DropDownList>

                                                                                                </td>

                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label4" runat="server" Text="Fecha Vinculacion"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <cc1:DatePicker ID="txtFechaCauVin" runat="server" AutoPostBack="True" Enabled="False" />

                                                                                                </td>
                                                                                                <td>Fecha Desvinculacion

                                                                                                </td>
                                                                                                <td>

                                                                                                    <cc1:DatePicker ID="dpFecDesvin" runat="server" AutoPostBack="True" Enabled="False" />

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label7" runat="server" Text="Tipo de Relación con la Cooperativa  : " Width="130px"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtCodTipRelaCoop" runat="server" ReadOnly="True" Width="20px"></asp:TextBox>
                                                                                                    <asp:DropDownList ID="ddlTipRelaCoop" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipRelaCoop_SelectedIndexChanged" Width="100px">
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label13" runat="server" Text="Socio Expuesto Políticamente" Width="150px"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:DropDownList ID="cmdExpPolitica" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmdExpPolitica_SelectedIndexChanged" Width="80px">
                                                                                                        <asp:ListItem Value="0">----</asp:ListItem>
                                                                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label14" runat="server" Text="Cargo"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtCargoPolitico" runat="server" Width="100px"></asp:TextBox>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label15" runat="server" Text="Vinculo/Parentesco PEP'S"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtVinculoPolitico" runat="server" Width="100px"></asp:TextBox>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="lblNombExpPoliti" runat="server" Text="Nombre :"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtNombPersonaPol" runat="server" Width="100px"></asp:TextBox>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label16" runat="server" Text="Vinculo/Parentesco :" Width="120px"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtVinculoPersona" runat="server" Width="100px"></asp:TextBox>

                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </fieldset>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Panel ID="pnlJuridicoD" runat="server" CssClass="PanelEst" Width="1100px">
                                                                        <fieldset style="width: 1100px">
                                                                            <table width="100%" border="1px">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Label22" runat="server" Text="Datos del Representante 1"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label24" runat="server" Text="Datos del Representante 2"></asp:Label>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td valign="top">
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>Tipo Id 1:
                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtTipoIDRep1" runat="server" Width="20px" Enabled="False"></asp:TextBox>
                                                                                                    <asp:DropDownList ID="ddlTipoIDRepre1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoIDRepre1_SelectedIndexChanged" Width="130px">
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>Cédula 1:
                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtCedulaRepEmp1" runat="server" CssClass="configuracionControles" Height="16px" Width="100px"></asp:TextBox>
                                                                                                    <asp:FilteredTextBoxExtender ID="txtCedulaRepEmp1_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCedulaRepEmp1">
                                                                                                    </asp:FilteredTextBoxExtender>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>Nombre:

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtRepreNom1" runat="server"></asp:TextBox>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>Apellido:

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtRepreApe1" runat="server"></asp:TextBox>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label30" runat="server" Text="Género: "></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:DropDownList ID="ddlGeneroRepres1" runat="server" AutoPostBack="True">
                                                                                                        <asp:ListItem Value="M">Masculino</asp:ListItem>
                                                                                                        <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                    <td valign="top">
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>Tipo ID 2:
                                                                                     <br />

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtTipoIDRepre2" runat="server" Width="20px" Enabled="False"></asp:TextBox>
                                                                                                    <asp:DropDownList ID="ddlTipoIDRepre2" runat="server" OnSelectedIndexChanged="ddlTipoIDRepre2_SelectedIndexChanged" Width="130px" AutoPostBack="True">
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>Cédula 2:</td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtCedulaRepEmp2" runat="server" CssClass="configuracionControles" Height="16px" Width="100px"></asp:TextBox>
                                                                                                    <asp:FilteredTextBoxExtender ID="txtCedulaRepEmp2_FilteredTextBoxExtender" runat="server" Enabled="True" FilterType="Numbers" TargetControlID="txtCedulaRepEmp2">
                                                                                                    </asp:FilteredTextBoxExtender>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>Nombre: </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtRepreNom2" runat="server" Style="font-weight: 700"></asp:TextBox>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>Apellido: </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtRepreApe2" runat="server"></asp:TextBox>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="Label29" runat="server" Text="Género: "></asp:Label>
                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:DropDownList ID="ddlGeneroRepres2" runat="server" AutoPostBack="True">
                                                                                                        <asp:ListItem Value="M">Masculino</asp:ListItem>
                                                                                                        <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                    <td>
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>EMail</td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtRepreEmail" runat="server" Width="150px"></asp:TextBox>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label9" runat="server" Text="Sueldo Promedio Mensual "></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtSueldoProMenPJ" runat="server"></asp:TextBox>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label10" runat="server" Text="Origen Ingre. Eco."></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtCodOriIngreEcoPJ" runat="server" Width="50px"></asp:TextBox>
                                                                                                    <asp:DropDownList ID="ddlOriIngreEcoPJ" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlOriIngreEcoPJ_SelectedIndexChanged">
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label8" runat="server" Text="Asesor de Negocios"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:TextBox ID="txtCodAsesorSJ" runat="server" Width="50px"></asp:TextBox>
                                                                                                    <asp:DropDownList ID="ddlAsesorSocioJuri" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlAsesorSocioJuri_SelectedIndexChanged" Width="120px">
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                    <td>
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label11" runat="server" Text="Causal Vinculación"></asp:Label>

                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtCodCausalVinPJ" runat="server" Width="50px"></asp:TextBox>
                                                                                                    <asp:DropDownList ID="ddlCausalVinPJ" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCausalVinPJ_SelectedIndexChanged" Width="100px">
                                                                                                    </asp:DropDownList>


                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label12" runat="server" Text="Fecha Vinculación"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <cc1:DatePicker ID="dtpFechaVinPJ" runat="server" />

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>Fecha Desvinculacion</td>
                                                                                                <td>

                                                                                                    <cc1:DatePicker ID="dpFechaDesvinPerJuri" runat="server" />

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>

                                                                                                    <asp:Label ID="Label19" runat="server" Text="¿Es Institución Financiera?"></asp:Label>

                                                                                                </td>
                                                                                                <td>

                                                                                                    <asp:DropDownList ID="ddlInsFinancieraPerJuri" runat="server" AutoPostBack="True">
                                                                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                                                                    </asp:DropDownList>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="cmdExpPoliticaJur" runat="server" AutoPostBack="True" Width="50px" Style="display: none">
                                                                                                        <asp:ListItem Value="0">----</asp:ListItem>
                                                                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                                <td></td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </fieldset>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top">
                                                                    <table style="width: 100%;">
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Panel ID="pnlNaturalD1" runat="server" CssClass="PanelEst">
                                                                                    <fieldset style="width: 300px">
                                                                                        <legend>Certificados De Votación</legend>
                                                                                        <table style="width: 100%;">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:GridView ID="grdCertificadosVotacion" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" CssClass="mGrid">
                                                                                                        <AlternatingRowStyle BackColor="White" />
                                                                                                        <Columns>
                                                                                                            <asp:BoundField DataField="NUM_CERTIFICADO" HeaderText="# Cert" />
                                                                                                            <asp:BoundField DataField="FECHA_CERT" HeaderText="Fecha" />
                                                                                                            <asp:BoundField DataField="OBSERVA_CERT" HeaderText="Observacion" />
                                                                                                        </Columns>
                                                                                                        <EditRowStyle BackColor="#2461BF" />
                                                                                                        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                                        <RowStyle BackColor="#EFF3FB" />
                                                                                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                                    </asp:GridView>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </fieldset>
                                                                                    <table style="width: 100%;">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Label ID="Label5" runat="server" Text="Tiene Seguro "></asp:Label>
                                                                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                                                        <asp:CheckBox ID="chkTieSegu" runat="server" OnCheckedChanged="chkTieSegu_CheckedChanged" AutoPostBack="True" />
                                                                                            </td>
                                                                                            <td>&nbsp;</td>
                                                                                        </tr>
                                                                                    </table>
                                                                                    <asp:Panel ID="PanelBeneficiarios" runat="server" Visible="False">
                                                                                        <fieldset style="width: 300px">

                                                                                            <legend>Beneficiarios Socio</legend>
                                                                                            <table style="width: 100%;">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:GridView ID="grdBeneficiarios" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" CssClass="mGrid">
                                                                                                            <AlternatingRowStyle BackColor="White" />
                                                                                                            <Columns>
                                                                                                                <asp:BoundField DataField="nombres_apellidos" HeaderText="Nombres y Apellidos" />
                                                                                                                <asp:BoundField DataField="parentesco" HeaderText="Parentesco" />
                                                                                                                <asp:BoundField DataField="porcentaje" HeaderText="Porcentaje" />
                                                                                                            </Columns>
                                                                                                            <EditRowStyle BackColor="#2461BF" />
                                                                                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                                            <RowStyle BackColor="#EFF3FB" />
                                                                                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                                        </asp:GridView>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </fieldset>
                                                                                    </asp:Panel>
                                                                                </asp:Panel>
                                                                            </td>
                                                                            <td valign="top">
                                                                                <fieldset style="width: 300px">
                                                                                    <legend>Celulares del Socio</legend>
                                                                                    <table style="width: 100%;">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:GridView ID="grdCelulares" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" CssClass="mGrid">
                                                                                                    <AlternatingRowStyle BackColor="White" />
                                                                                                    <Columns>
                                                                                                        <asp:BoundField DataField="NUMERO" HeaderText="Numero" />
                                                                                                        <asp:BoundField DataField="COMPANIA" HeaderText="Operadora" />
                                                                                                        <asp:BoundField DataField="OBSERVACIONES" HeaderText="Observacion" />
                                                                                                    </Columns>
                                                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                                </asp:GridView>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </fieldset>
                                                                                <fieldset style="width: 300px">
                                                                                    <table>
                                                                                        <tr>
                                                                                            <td class="auto-style57">
                                                                                                <asp:Label ID="lblRelaExt" runat="server" Text="Recibirá en su Cta. o Enviará desde su Cta. de la Cooperativa, Transferencias del/al Exterior (si/no)" Width="450px"></asp:Label>
                                                                                            </td>

                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="auto-style58">
                                                                                                <asp:CheckBox ID="chkRelaExt" runat="server" AutoPostBack="True" Text="  SI /NO" OnCheckedChanged="chkRelaExt_CheckedChanged" />

                                                                                            </td>
                                                                                        </tr>
                                                                                        <asp:Panel ID="panelRelaExt" runat="server" Visible="False">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblrecibire" runat="server" Text="Recibiré"></asp:Label>

                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtRecibire" runat="server" Width="300px"></asp:TextBox>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblenviare" runat="server" Text="Enviaré"></asp:Label>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtEnviare" runat="server" Width="300px"></asp:TextBox>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </asp:Panel>
                                                                                    </table>
                                                                                </fieldset>
                                                                            </td>

                                                                        </tr>

                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style56">
                                                                    <asp:Panel ID="pnlNaturalD2" runat="server" CssClass="PanelEst" Height="178px">
                                                                        <fieldset>
                                                                            <legend>Cargas Familiares</legend>
                                                                            <table style="width: 100%;">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Panel ID="Panel3" runat="server" Height="200px" ScrollBars="Vertical">
                                                                                            <asp:GridView ID="grdCargasFamiliares" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" CssClass="mGrid">
                                                                                                <AlternatingRowStyle BackColor="White" />
                                                                                                <Columns>
                                                                                                    <asp:BoundField DataField="NOMBRE_PARENTESCO" HeaderText="Parentesco" />
                                                                                                    <asp:BoundField DataField="FECHA_NACIMIENTO" HeaderText="Fecha Naci" />
                                                                                                    <asp:BoundField DataField="GENERO" HeaderText="Sexo" />
                                                                                                    <asp:BoundField DataField="CEDULA" HeaderText="Cedula" />
                                                                                                    <asp:BoundField DataField="NOMBRES" HeaderText="Nombres" />
                                                                                                    <asp:BoundField DataField="NOMBRE_ESCOLARIDAD" HeaderText="Instrucion" />
                                                                                                    <asp:BoundField DataField="NOMBRE_ESTAB_EDU" HeaderText="Estable Educativo" />
                                                                                                    <asp:BoundField DataField="OBSER" HeaderText="Observacion" />
                                                                                                </Columns>
                                                                                                <EditRowStyle BackColor="#2461BF" />
                                                                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                                <RowStyle BackColor="#EFF3FB" />
                                                                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                            </asp:GridView>
                                                                                        </asp:Panel>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </fieldset>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>

                                        </ContentTemplate>
                                    </asp:TabPanel>
                                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="TabPanel2">
                                        <HeaderTemplate>DIRECCIONES</HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                <ContentTemplate>
                                                    <fieldset>
                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td>Direccion del Socio</td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <table style="width: 100%;">
                                                                        <tr>
                                                                            <td>
                                                                                <asp:GridView ID="grdDireccion" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" AutoGenerateColumns="False" CssClass="mGrid">
                                                                                    <AlternatingRowStyle BackColor="White" />
                                                                                    <Columns>
                                                                                        <asp:BoundField DataField="fecha_ingreso" HeaderText="F. Ingreso" Visible="False" />
                                                                                        <asp:BoundField DataField="NOMBRE_LUGAR_DIR" HeaderText="Parroquia" />
                                                                                        <asp:BoundField DataField="mcli_barrio" HeaderText="Barrio" />
                                                                                        <asp:BoundField DataField="mcli_calle_prin" HeaderText="Calle Principal" />
                                                                                        <asp:BoundField DataField="mcli_numerocasa" HeaderText="# Casa" />
                                                                                        <asp:BoundField DataField="mcli_calle_secu" HeaderText="Calle Segundaria" />
                                                                                        <asp:BoundField DataField="mcli_sector" HeaderText="Sector" />
                                                                                        <asp:BoundField DataField="mcli_telefonos" HeaderText="Telefonos" Visible="False" />
                                                                                        <asp:BoundField DataField="Nombre_residencia" HeaderText="Residencia" Visible="False" />
                                                                                        <asp:BoundField DataField="tiempo_residencia" HeaderText="TT" Visible="False" />
                                                                                        <asp:BoundField DataField="nomtipo_tiempo" HeaderText="Tiempo" Visible="False" />
                                                                                        <asp:BoundField DataField="mcli_lat" HeaderText="Latitud" Visible="False" />
                                                                                        <asp:BoundField DataField="mcli_long" HeaderText="Longitud" Visible="False" />
                                                                                        <asp:BoundField DataField="tipo_sector" HeaderText="T Sector" Visible="False" />
                                                                                        <asp:BoundField DataField="marginal" HeaderText="Mariginal U o R" Visible="False" />
                                                                                    </Columns>
                                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                </asp:GridView>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>&#160;</td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </fieldset>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                    <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="TabPanel2">
                                        <HeaderTemplate>TRABAJOS</HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                                <ContentTemplate>
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>ACTIVIDADES PRINCIPALES<asp:Label ID="lblNuevoActPrincipal" runat="server"></asp:Label>
                                                                <asp:Label ID="lblbandera" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:GridView ID="grdTrabajoPrin" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" AutoGenerateColumns="False" CssClass="mGrid">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="fecha_ingreso" HeaderText="Fec Ing" />
                                                                        <asp:BoundField DataField="nombre_sector" HeaderText="Sector" />
                                                                        <asp:BoundField DataField="nombre_subsector" HeaderText="Sub Sector" />
                                                                        <asp:BoundField DataField="nombre_industria_nivel1" HeaderText="Industria" />
                                                                        <asp:BoundField DataField="cargo" HeaderText="C. Ocupacion" />
                                                                        <asp:BoundField DataField="razon_social" HeaderText="Nomb.Institucion" />
                                                                        <asp:BoundField DataField="direccion" HeaderText="Direccion" />
                                                                        <asp:BoundField DataField="telefono" HeaderText="Telefono" />
                                                                        <asp:BoundField DataField="tiempo_act_principal" HeaderText="TT" />
                                                                        <asp:BoundField DataField="nomtipo_tiempo" HeaderText="Tiempo" />
                                                                        <asp:BoundField DataField="observaciones" HeaderText="Act.Empresa" />
                                                                    </Columns>
                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                </asp:GridView>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>ACTIVIDAD SECUNDARIA
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:GridView ID="grdTrabajoSec" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" AutoGenerateColumns="False" CssClass="mGrid">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="fecha_ingreso" HeaderText="Fec Ing" />
                                                                        <asp:BoundField DataField="nombre_sector" HeaderText="Sector" />
                                                                        <asp:BoundField DataField="nombre_subsector" HeaderText="Sub Sector" />
                                                                        <asp:BoundField DataField="nombre_industria_nivel1" HeaderText="Industria" />
                                                                        <asp:BoundField DataField="cargo" HeaderText="C. Ocupacion" />
                                                                        <asp:BoundField DataField="razon_social" HeaderText="Nom Empleador" />
                                                                        <asp:BoundField DataField="direccion" HeaderText="Direccion" />
                                                                        <asp:BoundField DataField="direccion" HeaderText="Telefono" />
                                                                        <asp:BoundField DataField="tiempo_act_sec" HeaderText="TT" />
                                                                        <asp:BoundField DataField="nomtipo_tiempo" HeaderText="Tiempo" />
                                                                        <asp:BoundField DataField="observaciones" HeaderText="Observaciones" />
                                                                    </Columns>
                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                </asp:GridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                    <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="TabPanel2">
                                        <HeaderTemplate>REFERENCIAS BANCARIAS</HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                                <ContentTemplate>
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>
                                                                <asp:GridView ID="grdRefBancarias" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" AutoGenerateColumns="False" CssClass="mGrid">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="refb_tipo_cta" HeaderText="Tipo Cta" />
                                                                        <asp:BoundField DataField="refb_num_cta" HeaderText="Num Cta" />
                                                                        <asp:BoundField DataField="refb_nom_inst" HeaderText="Institucion" />
                                                                        <asp:BoundField DataField="refb_cifras" HeaderText="Cifras" />
                                                                        <asp:BoundField DataField="refb_observac" HeaderText="Observaciones" />
                                                                    </Columns>
                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                </asp:GridView>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>&nbsp;</td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                    <asp:TabPanel ID="TabPanel6" runat="server" HeaderText="TabPanel2">
                                        <HeaderTemplate>REFERENCIAS PERSONALES</HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                                <ContentTemplate>
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>
                                                                <asp:GridView ID="grdRefPersonales" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" AutoGenerateColumns="False" CssClass="mGrid">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="rper_nombre" HeaderText="Nombre" />
                                                                        <asp:BoundField DataField="rper_direccion" HeaderText="Direccion" />
                                                                        <asp:BoundField DataField="rper_telefono" HeaderText="Telefono" />
                                                                    </Columns>
                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                </asp:GridView>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>&nbsp;</td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                    <asp:TabPanel ID="TabPanel7" runat="server" HeaderText="TabPanel2">
                                        <HeaderTemplate>REFERENCIAS COMERCIALES</HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                                <ContentTemplate>
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>
                                                                <asp:GridView ID="grdRefComerciales" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" AutoGenerateColumns="False" CssClass="mGrid">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="reco_estableci" HeaderText="Establecimiento" />
                                                                        <asp:BoundField DataField="reco_deuda" HeaderText="Mto Deuda" />
                                                                        <asp:BoundField DataField="reco_plazo" HeaderText="Plazo" />
                                                                        <asp:BoundField DataField="nombre_per_plazo" HeaderText="Per Plazo" />
                                                                        <asp:BoundField DataField="reco_telefono" HeaderText="Telefono" />
                                                                    </Columns>
                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                </asp:GridView>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>&nbsp;</td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                    <asp:TabPanel ID="TabPanel8" runat="server" HeaderText="TabPanel2">
                                        <HeaderTemplate>RED DE RELACIONES</HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                                                <ContentTemplate>
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>
                                                                <asp:GridView ID="grdRefRedRelacion" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" AutoGenerateColumns="False" CssClass="mGrid">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="mcli_parentesco" HeaderText="Red Relacion" />
                                                                        <asp:BoundField DataField="mcli_fami_o_socio" HeaderText="Nombre" />
                                                                        <asp:BoundField DataField="mcli_direc_fami" HeaderText="Direccion" />
                                                                        <asp:BoundField DataField="mcli_telef_fami" HeaderText="Telefono" />
                                                                        <asp:BoundField DataField="nom_socio_si_no" HeaderText="Socio" />
                                                                        <asp:BoundField DataField="nom_tipo_relacion" HeaderText="Tipo Relacion" />
                                                                        <asp:BoundField DataField="conocido_por" HeaderText="Socio" />
                                                                        <asp:BoundField DataField="nom_calificacion" HeaderText="Calificacion" />
                                                                    </Columns>
                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                </asp:GridView>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>&nbsp;</td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                    <asp:TabPanel ID="TabPanel9" runat="server" HeaderText="TabPanel2">
                                        <HeaderTemplate>DATOS DE CONYUGE</HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                                                <ContentTemplate>
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td style="width: 150px">Tipo Id:</td>
                                                            <td>
                                                                <table style="width: 100%;">
                                                                    <tr>
                                                                        <td class="auto-style41">
                                                                            <asp:DropDownList ID="cmbTipoIDConyugue" runat="server" Width="300px">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <table style="width: 100%;">
                                                                                <tr>
                                                                                    <td>Cargar Codigo</td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px">Numero de Id:</td>
                                                            <td>
                                                                <asp:TextBox ID="txtNumeroIdConyuge" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px">Nombres:</td>
                                                            <td>
                                                                <asp:TextBox ID="txtNombresConyuge" runat="server" Width="200px"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px">Apellidos:</td>
                                                            <td>
                                                                <asp:TextBox ID="txtApellidosConyuge" runat="server" Width="200px"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px">Sexo:</td>
                                                            <td>
                                                                <asp:RadioButtonList ID="optSexoConyuge" runat="server" RepeatDirection="Horizontal">
                                                                    <asp:ListItem Value="M">Masculino</asp:ListItem>
                                                                    <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                                </asp:RadioButtonList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px;">Fecha Nacimiento</td>
                                                            <td>
                                                                <asp:TextBox ID="txtFechaNacimientoConyu" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px;">Lugar Nacimiento</td>
                                                            <td>
                                                                <asp:TextBox ID="txtCodigoLugarNaciConyu" Enabled="false" runat="server"></asp:TextBox>
                                                                <asp:TextBox ID="txtNombreLugarConyu" Width="300px" Enabled="false" runat="server"></asp:TextBox>
                                                                <input id="hidCodLConyu" type="hidden" /><input id="hidNomLConyu" type="hidden" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px;">Profesion</td>
                                                            <td>
                                                                <asp:TextBox ID="txtCodigoProfecionConyuge" runat="server" AutoPostBack="true" Width="40px"></asp:TextBox>
                                                                <asp:DropDownList ID="cmbProfesionConyuge" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbProfesionConyuge_SelectedIndexChanged" Width="200px">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px;">Actividad Economica</td>
                                                            <td>
                                                                <asp:TextBox ID="txtCodigoSectorConyu" runat="server" AutoPostBack="true" Width="50px"></asp:TextBox>
                                                                &nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtProfesionConyuge" runat="server"></asp:TextBox>
                                                                &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;
                                                            <asp:TextBox ID="txtCodigoSubSectorConyu" runat="server" AutoPostBack="true" Width="50px"></asp:TextBox>
                                                                <asp:DropDownList ID="cmbSubSectorConyu" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbSubSectorConyu_SelectedIndexChanged" Width="200px">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <div class="popup_Buttons" style="display: none">
                                                                    <input id="btnOk0" type="button" value="Done" />
                                                                    <input id="btnCanc0" type="button" value="Cancel" />
                                                                </div>

                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px">Ocupacion</td>
                                                            <td>
                                                                <asp:TextBox ID="txtCodigoIndustriaConyuge" runat="server" AutoPostBack="True" Width="50px"></asp:TextBox>
                                                                <asp:DropDownList ID="cmbIndustriaConyuge" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbIndustriaConyuge_SelectedIndexChanged" Width="150px">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px">Nivel Instruccion</td>
                                                            <td>
                                                                <asp:TextBox ID="txtCodigoNivelInstrucionConyuge" runat="server" AutoPostBack="True" Width="50px"></asp:TextBox>
                                                                <asp:DropDownList ID="cmbInstrccionConyuge" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbInstrccionConyuge_SelectedIndexChanged" Width="150px">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px">Ingresos Conyuge</td>
                                                            <td>
                                                                <asp:TextBox ID="txtIngresosConyuge" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px">Lugar Trabajo</td>
                                                            <td>
                                                                <asp:TextBox ID="txtLugarTrabajoConyuge" runat="server" Width="200px"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                    <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="TabPanel2">
                                        <HeaderTemplate>DIRECCION DE LA CONYUGUE</HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                                <ContentTemplate>
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>Direccion del Conyugue<asp:Label ID="lblNuevoDireConyu" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>&nbsp;</td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table style="width: 100%;">
                                                                    <tr>
                                                                        <td>
                                                                            <asp:GridView ID="grdDireccionConyu" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" CssClass="mGrid">
                                                                                <AlternatingRowStyle BackColor="White" />
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="Fecha_Ingreso" HeaderText="F. Ingreso" />
                                                                                    <asp:BoundField DataField="NOMBRE_LUGAR_DIR" HeaderText="Parroquia" />
                                                                                    <asp:BoundField DataField="MCLI_BARRIO" HeaderText="Barrio" />
                                                                                    <asp:BoundField DataField="Mcli_Calle_Prin" HeaderText="Calle Principal" />
                                                                                    <asp:BoundField DataField="Mcli_Numerocasa" HeaderText="# Casa" />
                                                                                    <asp:BoundField DataField="Mcli_Calle_Secu" HeaderText="Calle Segundaria" />
                                                                                    <asp:BoundField DataField="Mcli_Sector" HeaderText="Sector" />
                                                                                    <asp:BoundField DataField="Mcli_Telefonos" HeaderText="Telefonos" />
                                                                                    <asp:BoundField DataField="Nombre_residencia" HeaderText="Residencia" />
                                                                                    <asp:BoundField DataField="Tiempo_Residencia" HeaderText="TT" />
                                                                                    <asp:BoundField DataField="nomtipo_tiempo" HeaderText="Tiempo" />
                                                                                </Columns>
                                                                                <EditRowStyle BackColor="#2461BF" />
                                                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                <RowStyle BackColor="#EFF3FB" />
                                                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                            </asp:GridView>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>&nbsp;</td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                    <asp:TabPanel ID="TabPanel10" runat="server" HeaderText="TabPanel2">
                                        <HeaderTemplate>SOCIOS VINCULADOS</HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                                                <ContentTemplate>
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>Socios Vinculados</td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table style="width: 100%;">
                                                                    <tr>
                                                                        <td>
                                                                            <asp:GridView ID="grdVinculados" runat="server" Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="mGrid">
                                                                                <AlternatingRowStyle BackColor="White" />
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="codigo_socio_v" HeaderText="Socio Vinculado" />
                                                                                    <asp:BoundField DataField="mcli_numero_id" HeaderText="Cedula" />
                                                                                    <asp:BoundField DataField="nombre_socio_vincula" HeaderText="Nombres Socio" />
                                                                                    <asp:BoundField DataField="nombre_parentesco" HeaderText="Relacion" />
                                                                                    <asp:BoundField DataField="telefono" HeaderText="Telefono" />
                                                                                    <asp:BoundField DataField="observacion" HeaderText="Observacion" />
                                                                                </Columns>
                                                                                <EditRowStyle BackColor="#2461BF" />
                                                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                <RowStyle BackColor="#EFF3FB" />
                                                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                            </asp:GridView>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>&nbsp;</td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>&nbsp;</td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ContentTemplate>
                                    </asp:TabPanel>

                                    <asp:TabPanel ID="TabPanel11" runat="server" HeaderText="TabPanel2">
                                        <HeaderTemplate>FLUJO DE CAJA</HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                                                <ContentTemplate>
                                                    <fieldset style="width: 97%">
                                                        <legend>DETALLE FLUJO CAJA MENSUAL FAMILIAR</legend>
                                                        <table style="width: 50%;">
                                                            <tr>
                                                                <td class="auto-style41">
                                                                    <table style="width: 113%;">
                                                                        <tr>
                                                                            <td colspan="4" class="etiquetaFormulario">MONTOS APROXIMADOS DE ENDEUDAMIENTO Y CUOTA A PAGAR&nbsp; </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="etiquetaFormulario">Monto Total de Endeudamiento: </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtTotalEndeudamiento" runat="server"></asp:TextBox></td>
                                                                            <td class="etiquetaFormulario">Cuota Mensual </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtCuotaMensual" runat="server"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="etiquetaFormulario">Nomb. Negocio:</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtNombNego" runat="server"></asp:TextBox>
                                                                            </td>
                                                                            <td class="etiquetaFormulario">Ingresos: </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtIngresosNego" runat="server"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="etiquetaFormulario">Cargo:</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtCargoNego" runat="server"></asp:TextBox>
                                                                            </td>
                                                                            <td class="etiquetaFormulario">Actividad Negocio: </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtActNego" runat="server"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="etiquetaFormulario">Fecha Ingreso:</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtFechaIng" runat="server"></asp:TextBox>
                                                                            </td>
                                                                            <td class="etiquetaFormulario">Direccion</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtDirNego" runat="server"></asp:TextBox>
                                                                            </td>
                                                                            <td>Telefono: </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtTelfNego" runat="server"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style41">
                                                                    <fieldset class="FiSetSC">
                                                                        <legend>NEGOCIOS DEL SOCIO</legend>
                                                                        <table style="width: 50%">
                                                                            <tr>
                                                                                <td class="auto-style54">Tiene Negocio<asp:CheckBox ID="chkTieneNegocio" runat="server" AutoPostBack="True"
                                                                                    Text="SI/NO" OnCheckedChanged="chkTieneNegocio_CheckedChanged" /></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td class="auto-style54">
                                                                                    <asp:Panel ID="Panel5" runat="server" Width="999px">
                                                                                        <div style="width: 100%; height: 130px; overflow: scroll;">

                                                                                            <asp:GridView ID="grdNegocio" runat="server" AutoGenerateColumns="False"
                                                                                                CellPadding="4" ForeColor="#333333" GridLines="None" Width="50px" CssClass="mGrid">
                                                                                                <AlternatingRowStyle BackColor="White" />
                                                                                                <Columns>
                                                                                                    <asp:TemplateField HeaderText="Num">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblSec" runat="server"
                                                                                                                Text='<%# DataBinder.Eval(Container.DataItem, "RowNumber")%>'>
                                                                                                            </asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Actividad">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:DropDownList ID="cmbActividad" Width="150px" runat="server"></asp:DropDownList>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Tamaño">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:DropDownList ID="cmbTamano" Width="100px" runat="server">
                                                                                                                <asp:ListItem Value="G">Grande</asp:ListItem>
                                                                                                                <asp:ListItem Value="M">Mediano</asp:ListItem>
                                                                                                                <asp:ListItem Value="P">Pequeño</asp:ListItem>
                                                                                                            </asp:DropDownList>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Tipo">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:DropDownList ID="cmbTipo" Width="100px" runat="server"></asp:DropDownList>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Ventas">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:TextBox ID="txtVentas" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtVentas"
                                                                                                                FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                                                            </asp:FilteredTextBoxExtender>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Ctas x Cobrar">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:TextBox ID="txtCtasxCobrar" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtCtasxCobrar"
                                                                                                                FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                                                            </asp:FilteredTextBoxExtender>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Compr/Cost.V">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:TextBox ID="txtComprasCost" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtComprasCost"
                                                                                                                FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                                                            </asp:FilteredTextBoxExtender>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="ManoOb. Directa">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:TextBox ID="txtManoObraDirecta" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" TargetControlID="txtManoObraDirecta"
                                                                                                                FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                                                            </asp:FilteredTextBoxExtender>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Gast. Empresa">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:TextBox ID="txtGastosEmpresa" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" TargetControlID="txtGastosEmpresa"
                                                                                                                FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                                                            </asp:FilteredTextBoxExtender>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Deudas Empresa">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:TextBox ID="txtDeudaEmpresa" onblur="NewFila()" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtDeudaEmpresa"
                                                                                                                FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                                                            </asp:FilteredTextBoxExtender>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Actividad">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:DropDownList ID="cmbActividad1" Width="150px" runat="server">
                                                                                                                <asp:ListItem Value="P">Primario</asp:ListItem>
                                                                                                                <asp:ListItem Value="S">Segundario</asp:ListItem>
                                                                                                            </asp:DropDownList>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                </Columns>
                                                                                                <EditRowStyle BackColor="#2461BF" />
                                                                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                                <RowStyle BackColor="#EFF3FB" />
                                                                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                            </asp:GridView>
                                                                                        </div>
                                                                                    </asp:Panel>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td class="auto-style54">
                                                                                    <asp:Panel ID="Panel6" runat="server">
                                                                                        <table style="width: 86%;">
                                                                                            <tr>
                                                                                                <td>&nbsp;</td>
                                                                                                <td class="etiquetaFormulario">Ventas</td>
                                                                                                <td class="etiquetaFormulario">Ctas X Cobrar</td>
                                                                                                <td class="etiquetaFormulario">Compra / Costos</td>
                                                                                                <td class="etiquetaFormulario">Valor Mano Directo</td>
                                                                                                <td class="etiquetaFormulario">Gasto Empresa</td>
                                                                                                <td class="etiquetaFormulario">Deuda Empresa</td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td class="etiquetaFormulario">Totales=========&gt;</td>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblTotalVentas" runat="server"></asp:Label></td>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblTotalCtasCobrar" runat="server"></asp:Label></td>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblTotalComprarCosto" runat="server"></asp:Label></td>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblTotalManoDirecto" runat="server"></asp:Label></td>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblTotalGastoEmpresa" runat="server"></asp:Label></td>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblTotalDeudaEmpresa" runat="server"></asp:Label></td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </asp:Panel>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td class="auto-style54">
                                                                                    <table style="width: 86%;">
                                                                                        <tr>
                                                                                            <td class="etiquetaFormulario">INGRESOS</td>
                                                                                            <td class="etiquetaFormulario">GASTOS</td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td valign="top">
                                                                                                <div style="width: 74.5%; height: 130px; overflow: scroll;">
                                                                                                    <asp:GridView ID="grdIngresos" runat="server" AutoGenerateColumns="False"
                                                                                                        CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="mGrid">
                                                                                                        <AlternatingRowStyle BackColor="White" />
                                                                                                        <Columns>
                                                                                                            <asp:BoundField DataField="codigo" HeaderText="Cod" />
                                                                                                            <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Ingreso" />
                                                                                                            <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                                                                            <asp:BoundField DataField="observacion" HeaderText="Observacion" />
                                                                                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                                                                                        </Columns>
                                                                                                        <EditRowStyle BackColor="#2461BF" />
                                                                                                        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                                        <RowStyle BackColor="#EFF3FB" />
                                                                                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                                    </asp:GridView>
                                                                                                </div>
                                                                                            </td>
                                                                                            <td valign="top">
                                                                                                <div style="width: 75.8%; height: 130px; overflow: scroll;">
                                                                                                    <asp:GridView ID="grdEgresos" runat="server" AutoGenerateColumns="False"
                                                                                                        CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="mGrid">
                                                                                                        <AlternatingRowStyle BackColor="White" />
                                                                                                        <Columns>
                                                                                                            <asp:BoundField DataField="codigo" HeaderText="Cod" />
                                                                                                            <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Egreso" />
                                                                                                            <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                                                                            <asp:BoundField DataField="observacion" HeaderText="Observacion" />

                                                                                                        </Columns>
                                                                                                        <EditRowStyle BackColor="#2461BF" />
                                                                                                        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                                        <RowStyle BackColor="#EFF3FB" />
                                                                                                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                                    </asp:GridView>
                                                                                                </div>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="etiquetaFormulario">TOTAL INGRESOS&nbsp; =======&gt;&nbsp;
                                                                                                <asp:Label ID="lblTotalIngresos" runat="server"></asp:Label></td>
                                                                                            <td class="etiquetaFormulario">TOTAL GASTOS&nbsp; =======&gt;&nbsp;
                                                                                                <asp:Label ID="lblTotalGastos" runat="server"></asp:Label></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td colspan="2">
                                                                                                <table style="width: 75%;">
                                                                                                    <tr>
                                                                                                        <td>&nbsp;</td>
                                                                                                        <td class="etiquetaFormulario">INDICADORES</td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td align="center" class="style18">&nbsp;</td>
                                                                                                        <td class="style18">
                                                                                                            <table style="width: 100%;">
                                                                                                                <tr>
                                                                                                                    <td class="etiquetaFormulario">TOTAL INGRESOS GENERAL ======&gt;<asp:Label ID="lblTotalIngresosGeneral"
                                                                                                                        runat="server"></asp:Label></td>
                                                                                                                    <td class="etiquetaFormulario">SALDO NETO ======&gt;<asp:Label ID="lblSaldoNeto" runat="server"></asp:Label></td>
                                                                                                                    <td class="etiquetaFormulario">UTILIDADNETA ======&gt;<asp:Label ID="lblUtilidadNeta" runat="server"></asp:Label></td>
                                                                                                                </tr>
                                                                                                            </table>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </fieldset>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </fieldset>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ContentTemplate>
                                    </asp:TabPanel>

                                    <asp:TabPanel ID="TabPanel12" runat="server" HeaderText="TabPanel2">
                                        <HeaderTemplate>INF. FINANCIERA</HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                                                <ContentTemplate>
                                                    <fieldset class="fieldSetCierreCaja">
                                                        <legend>SITUACION PATRIMONIAL</legend>
                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td class="etiquetaFormulario">ACTIVOS (BIENES QUE POSEE)</td>
                                                                <td rowspan="2" valign="top" class="etiquetaFormulario">PATRIMONIO<br />
                                                                    <asp:Label ID="lblTotalPatrimonio" runat="server" Text=""></asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 56%">
                                                                    <div style="width: 59.6%; height: 130px; overflow: scroll;">
                                                                        <asp:GridView ID="grdActivos" runat="server" AutoGenerateColumns="False"
                                                                            CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="mGrid">
                                                                            <AlternatingRowStyle BackColor="White" />
                                                                            <Columns>
                                                                                <asp:BoundField DataField="codigo" HeaderText="Codigo" />
                                                                                <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Activo" />
                                                                                <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                                                <asp:BoundField DataField="observacion" HeaderText="Observaciones" />
                                                                            </Columns>
                                                                            <EditRowStyle BackColor="#2461BF" />
                                                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                            <RowStyle BackColor="#EFF3FB" />

                                                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="etiquetaFormulario">TOTAL ACTIVOS ======&gt;<asp:Label ID="lblTotalActivos" runat="server"></asp:Label></td>
                                                                <td>&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td>&nbsp;</td>
                                                                <td>&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td class="etiquetaFormulario">PASIVOS (DEUDAS QUE TIENE)</td>
                                                                <td rowspan="2" valign="bottom">&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div style="width: 55.9%; height: 130px; overflow: scroll;">
                                                                        <asp:GridView ID="grdPasivos" runat="server" AutoGenerateColumns="False"
                                                                            CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="mGrid">
                                                                            <AlternatingRowStyle BackColor="White" />
                                                                            <Columns>
                                                                                <asp:BoundField DataField="codigo" HeaderText="Codigo" />
                                                                                <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Pasivo" />
                                                                                <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                                                <asp:BoundField DataField="observacion" HeaderText="Observaciones" />
                                                                            </Columns>
                                                                            <EditRowStyle BackColor="#2461BF" />
                                                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                            <RowStyle BackColor="#EFF3FB" />
                                                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="etiquetaFormulario">TOTAL PASIVOS ======&gt;<asp:Label ID="lblTotalPasivos" runat="server"></asp:Label></td>
                                                                <td>&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style47"></td>
                                                            </tr>
                                                        </table>
                                                    </fieldset>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                </asp:TabContainer>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButtonDOCUFIN" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUFIN" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUFIN" Drag="true"
                OkControlID="btnOkayDOCUFIN" PopupControlID="PanelDOCUFIN"
                TargetControlID="LinkButtonDOCUFIN">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUFIN" value="Done" type="button" />
                <input id="btnCancelDOCUFIN" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUFIN" type="hidden" />
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position:fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
