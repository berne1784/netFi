<%@ Page Language="C#" AutoEventWireup="true" CodeFile="mantEmp.aspx.cs" Inherits="Default3" MasterPageFile="~/Principal.master" Title="Información del Empleado" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" src="../jquery/jquery-1.8.2.js"></script>

    <script type="text/javascript">

        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodEmp.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtCodEmp.UniqueID %>", "");
        }

        function NewExpanseOkayPR() {
            document.getElementById('<%=txtCodigoPersonaReemplaza.ClientID %>').value = window.parent.document.getElementById('HiddenPR').value;
        } 

        function NewExpanseOkayObtenerSocio() {
            document.getElementById('<%=txtCodSocio.ClientID %>').value = window.parent.document.getElementById('HiddenCS').value;  
            __doPostBack("<%= btnCargaDatosSocio.UniqueID %>", "");
        }

        function NewExpanseOkayLG(vari) {
            if (vari == 'GAR') {
                document.getElementById('<%=txtCodDirEmpleado.ClientID %>').value = document.getElementById('hidCodL').value;
                document.getElementById('<%=txtDescDirEmpleado.ClientID %>').value = document.getElementById('hidNomL').value;
            }

            if (vari == 'PARR') {
                document.getElementById('<%=txtCodDirConyuge.ClientID %>').value = document.getElementById('hidCodLP').value;
                document.getElementById('<%=txtDescDirConyuge.ClientID %>').value = document.getElementById('hidNomLP').value;
            }

            if (vari == 'CONY') {
                document.getElementById('<%=txtCodLugNacEmp.ClientID %>').value = document.getElementById('hidCodLConyu').value;
                document.getElementById('<%=txtLugNacEmp.ClientID %>').value = document.getElementById('hidNomLConyu').value;
            }

            if (vari == 'HISTLAB') {
                document.getElementById('<%=txtCodLugarEmpresaHistorialLaboral.ClientID %>').value = document.getElementById('hidCodLHistLab').value;
                document.getElementById('<%=txtLugarEmpresaHistorialLaboral.ClientID %>').value = document.getElementById('hidNomLHistLab').value;
            }

            if (vari == 'REFPERS') {
                document.getElementById('<%=txtCodLugTrabReferenciasPersonales.ClientID %>').value = document.getElementById('hidCodLREFPERS').value;
                document.getElementById('<%=txtLugTrabReferenciasPersonales.ClientID %>').value = document.getElementById('hidNomLREFPERS').value;
            }

            if (vari == 'DATOSHIJOS') {
                document.getElementById('<%=txtCodLugNacDatosHijos.ClientID %>').value = document.getElementById('hidCodLDH').value;
                document.getElementById('<%=txtLugNacDatosHijos.ClientID %>').value = document.getElementById('hidNomLDH').value;
            }

            if (vari == 'BIENESINMUEB') {
                document.getElementById('<%=txtCodLugBienInmueble.ClientID %>').value = document.getElementById('hidCodLBI').value;
                document.getElementById('<%=txtLugBienInmueble.ClientID %>').value = document.getElementById('hidNomLBI').value;
            }

            if (vari == 'BIENESEFECT') {
                document.getElementById('<%=txtCodLugarTieneEfectivo.ClientID %>').value = document.getElementById('hidCodLBE').value;
                document.getElementById('<%=txtLugarTieneEfectivo.ClientID %>').value = document.getElementById('hidNomLBE').value;
            }

            if (vari == 'PASIVOS') {
                document.getElementById('<%=txtCodLugPasivo.ClientID %>').value = document.getElementById('hidCodLPAS').value;
                document.getElementById('<%=txtLugPasivo.ClientID %>').value = document.getElementById('hidNomLPAS').value;
            }

            if (vari == 'PRIMARIA') {
                document.getElementById('<%=txtCodLugarPrimaria.ClientID %>').value = document.getElementById('hidCodLPrim').value;
                document.getElementById('<%=txtDescLugarPrimaria.ClientID %>').value = document.getElementById('hidNomLPrim').value;
            }

            if (vari == 'SECUNDARIA') {
                document.getElementById('<%=txtCodLugarSecundaria.ClientID %>').value = document.getElementById('hidCodLSecu').value;
                document.getElementById('<%=txtDescLugarSecundaria.ClientID %>').value = document.getElementById('hidNomLSecu').value;
            }
        }

        function previewFile() {

            var preview = document.querySelector('#<%=ImgFoto.ClientID %>');
            var file = document.querySelector('#<%=FileUpload1.ClientID %>').files[0];
            var reader = new FileReader();

            reader.onloadend = function () {
                preview.src = reader.result;
            }

            if (file) {
                reader.readAsDataURL(file);
            } else {
                preview.src = "";
            }
        }


        function NewExpanseOkayR(vari) {
            if (vari == 'RDT') {
                document.getElementById('<%=txtCodRubro.ClientID %>').value = document.getElementById('hidCodRDT').value;
                document.getElementById('<%=txtDescripcionRubro.ClientID %>').value = document.getElementById('hidNomRDT').value;
            }
        }
        function CancelarR() {
        }

        function NewExpanseOkayCAR(vari) {
            if (vari == 'CAR') {
                document.getElementById('<%=txtCodigoCargo.ClientID %>').value = document.getElementById('hidCodCAR').value;
                document.getElementById('<%=txtNombreCargo.ClientID %>').value = document.getElementById('hidNomCAR').value; 
                document.getElementById('<%=txtSueldoEmp.ClientID %>').value = document.getElementById('hidRemu').value; 
                document.getElementById('<%=txtTipoCargo.ClientID %>').value = document.getElementById('hidTipoCargo').value;
                document.getElementById('<%=txtAuxVinculado.ClientID %>').value = document.getElementById('hidEsVinculado').value;
                __doPostBack("<%= auxButVinculado.UniqueID %>", "");
            }
        }
        function CancelarCAR() {
        }

        function CargarAcordeon() {
            acordeon();
            var acordeonId = getCookie('IdAcordeon');
            $('#' + acordeonId).next('.acordeon-content').show();
        }

        function getCookie(cname) {
            var name = cname + "=";
            var decodedCookie = decodeURIComponent(document.cookie);
            var ca = decodedCookie.split(';');
            for (var i = 0; i < ca.length; i++) {
                var c = ca[i];
                while (c.charAt(0) == ' ') {
                    c = c.substring(1);
                }
                if (c.indexOf(name) == 0) {
                    return c.substring(name.length, c.length);
                }
            }
            return "";
        }

        $(document).ready(function () {
            var acordeonId = getCookie('IdAcordeon');
            $('#' + acordeonId).next('.acordeon-content').show();
        });

        function EliminarCookie() {
            document.cookie = 'IdAcordeon=0';
        }

        function cargardatos() {
            __doPostBack("<%= btnCargaDatosSocio.UniqueID %>", "");
        }

        function CancelarLN() {
        }

        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }

    </script>

</asp:Content>
<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelEmpleado" runat="server">
        <ContentTemplate>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox2" runat="server" />

            <asp:Label ID="lblCargoActual" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblFechaInicialCargoActual" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblFechaFinCargoActual" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblCodigoPersonaRemplazaCargoActual" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblNombrePersonaRemplazaCargoActual" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblSucursalCargoActual" runat="server" Visible="false"></asp:Label>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" CssClass="col-10" Text="Eliminar" OnClick="btnEliminar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnDocumentos" runat="server" CssClass="col-10" Text="Documentos" OnClick="btnDocumentos_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnImprimirHojaVida" runat="server" CssClass="col-10" Text="Imp. Hoja de Vida" OnClick="btnImprimirHojaVida_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnImprimirFormulario" runat="server" CssClass="col-10" Text="Imp. F. Conozca su Empleado" OnClick="btnImprimirFormulario_Click" />
                    </div>
                </div>
                <div class="col-8 caja">
                    <div class="col-10 flex flex-wrap" style="margin-bottom: 15px;">
                        <asp:Label ID="Label1" runat="server" Text="Label" Visible="False"></asp:Label>
                        <div class="col-10 flex flex-align-items-center" style="margin-bottom: 10px;">
                            <asp:Label ID="Label22" runat="server" Text="Empleado: " Style="margin-right: 5px;"></asp:Label>
                            <asp:TextBox ID="txtCodEmp" runat="server" AutoPostBack="True" OnTextChanged="txtCodEmp_TextChanged" CssClass="col-1 txt-align-right" ToolTip="Buscar Por Codigo"></asp:TextBox>
                            <asp:TextBox ID="txtNombreEmpleado" runat="server" Enabled="False" Font-Bold="True" ReadOnly="True" ForeColor="#012840" CssClass="col-3"></asp:TextBox>
                            <asp:Button ID="btnBuscarEmpleado" runat="server" Text="..." OnClick="btnBuscarEmpleado_Click" />
                            <input id="Hiddeni" type="hidden" />
                        </div>
                    </div>

                    <div class="acordeon col-10">
                        <div class="acordeon-item" id="dvAcorItem">
                            <div class="acordeon-header txt-align-center" id="DatGen">DATOS GENERALES</div>
                            <div class="acordeon-content"> 
                                <asp:TabContainer ID="TabContainerdatosGenerales" runat="server" ActiveTabIndex="0" Height="400px" Width="100%" CssClass="tabs flex flex-wrap col-10">  
                                    <asp:TabPanel ID="TabPanel7" runat="server" HeaderText="GENERALES">
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-wrap">
                                                <%--nuevo--%> 
                                                  <div class="col-10 caja">
                                                      <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                          <div class="col-1">
                                                              <asp:Label ID="Label7" runat="server" Text="Código Socio:"></asp:Label>
                                                          </div>
                                                          <div class="col-1">
                                                              <input id="HiddenCS" type="hidden" />
                                                              <asp:TextBox ID="txtCodSocio" runat="server" CssClass="col-4" ToolTip="Numerico" OnBlur="cargardatos();"></asp:TextBox>
                                                              <asp:Button ID="btnCargaDatosSocio" runat="server" Text="Button" Style="display: none" OnClick="btnCargaDatosSocio_Click" />
                                                              <asp:RequiredFieldValidator
                                                                  ID="RequiredFieldValidator12"
                                                                  runat="server"
                                                                  Text="*"
                                                                  ForeColor="Red"
                                                                  ErrorMessage="Codigo Socio es requerido..."
                                                                  ControlToValidate="txtCodSocio"
                                                                  ValidationGroup="empleados"
                                                                  SetFocusOnError="True"
                                                                  Display="Dynamic" /> 
                                                               <asp:Button ID="buscarSocio" runat="server" Text="..." OnClick="buscarSocio_Click" />
                                                          </div>

                                                          <div class="col-1">
                                                              <asp:Label ID="lblCodEmpleado" runat="server" CssClass="etiquetaLabel" Text="Codigo Empleado:"></asp:Label>
                                                          </div>
                                                          <div class="col-1">
                                                              <asp:TextBox ID="txtCodEmpNuevo" runat="server" OnTextChanged="txtCodEmpNuevo_TextChanged" Enabled="False" AutoPostBack="True" CssClass="col-4"></asp:TextBox>
                                                          </div>

                                                          <div class="col-1">
                                                              <asp:Label ID="lblCodReferencia" runat="server" Text="Codigo Referencia:"></asp:Label>
                                                          </div>
                                                          <div class="col-2">
                                                              <asp:TextBox ID="txtCodReferencia" runat="server" CssClass="col-9"></asp:TextBox>
                                                              <asp:RequiredFieldValidator
                                                                  ID="RequiredFieldValidator1"
                                                                  runat="server"
                                                                  Text="*"
                                                                  ForeColor="Red"
                                                                  ErrorMessage="Cod. Referencia es requerido..."
                                                                  ControlToValidate="txtCodReferencia"
                                                                  ValidationGroup="empleados"
                                                                  SetFocusOnError="True"
                                                                  Display="None" />
                                                              <asp:ValidatorCalloutExtender
                                                                  ID="RequiredFieldValidator1_ValidatorCalloutExtender"
                                                                  runat="server"
                                                                  BehaviorID="RequiredFieldValidator1_ValidatorCalloutExtender"
                                                                  TargetControlID="RequiredFieldValidator1">
                                                              </asp:ValidatorCalloutExtender>
                                                          </div>

                                                          <div class="col-1">
                                                              <asp:Label ID="Label23" runat="server" Text="Código Marcación:"></asp:Label>
                                                          </div>
                                                          <div class="col-2">
                                                              <asp:TextBox ID="txtCodigoMarcacion" CssClass="col-4" runat="server"></asp:TextBox>
                                                          </div>
                                                      </div>

                                                </div>
                                                <div class="col-6 caja">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                        <div class="col-4">
                                                            <asp:Label ID="Label21" runat="server" Text="Numero de Cuenta:"></asp:Label>
                                                        </div>
                                                        <div class="col-6">
                                                            <asp:DropDownList ID="ddlCuentaAhorros" CssClass="col-4" runat="server"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label8" runat="server" Text="Tipo Id:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtTipoIdEmp" runat="server" AutoPostBack="True" OnTextChanged="txtTipoIdEmp_TextChanged" CssClass="col-1" Enabled="False"></asp:TextBox>
                                                            <asp:DropDownList ID="ddlTipoIdEmp" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoIdEmp_SelectedIndexChanged" CssClass="col-8"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label10" runat="server" Text="Num. Id:"></asp:Label>
                                                        </div>

                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtIdEmp" runat="server" CssClass="TextBox" OnTextChanged="txtIdEmp_TextChanged" AutoPostBack="True"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator2"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Num. Id es requerido..."
                                                                ControlToValidate="txtIdEmp"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>

                                                        <div class="col-2">
                                                        </div>
                                                        <div class="col-3">
                                                        </div>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label24" runat="server" Text="Apellido Paterno:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtApePatEmp" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator3"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Apellido Paterno es requerido..."
                                                                ControlToValidate="txtApePatEmp"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label25" runat="server" Text="Apellido Materno:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtApMatEmp" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator4"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Apellido Materno es requerido..."
                                                                ControlToValidate="txtApMatEmp"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label26" runat="server" Text="Nombres:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtNomEmp" runat="server" CssClass="col-9"></asp:TextBox>
                                                                <asp:RequiredFieldValidator
                                                                    ID="RequiredFieldValidator5"
                                                                    runat="server"
                                                                    Text="*"
                                                                    ForeColor="Red"
                                                                    ErrorMessage="Nombres es requerido..."
                                                                    ControlToValidate="txtNomEmp"
                                                                    ValidationGroup="empleados"
                                                                    SetFocusOnError="True"
                                                                    Display="Dynamic" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label12" runat="server" Text="Nacionalidad:"></asp:Label>
                                                            </div>
                                                            <div class="col-3">
                                                                <asp:TextBox ID="txtNacionalidadEmp" runat="server" CssClass="col-9"></asp:TextBox>
                                                                <asp:RequiredFieldValidator
                                                                    ID="RequiredFieldValidator6"
                                                                    runat="server"
                                                                    Text="*"
                                                                    ForeColor="Red"
                                                                    ErrorMessage="Nacionalidad es requerido..."
                                                                    ControlToValidate="txtNacionalidadEmp"
                                                                    ValidationGroup="empleados"
                                                                    SetFocusOnError="True"
                                                                    Display="Dynamic" />
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:Label ID="Label11" runat="server" Text="Fecha Nacimiento:"></asp:Label>
                                                            </div>
                                                            <div class="col-3">
                                                                <cc1:DatePicker ID="txtFecNacEmpleado" runat="server" CalendarDate="" TextCssClass="" Width="85px" CssClass="col-9" />
                                                                <asp:RequiredFieldValidator
                                                                    ID="RequiredFieldValidator7"
                                                                    runat="server"
                                                                    Text="*"
                                                                    ForeColor="Red"
                                                                    ErrorMessage="Fecha Nacimiento es requerido..."
                                                                    ControlToValidate="txtFecNacEmpleado"
                                                                    ValidationGroup="empleados"
                                                                    SetFocusOnError="True"
                                                                    Display="Dynamic" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label9" runat="server" Text="Lugar Nacimiento:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtCodLugNacEmp" runat="server" AutoPostBack="True" Enabled="False" OnTextChanged="txtCodLugNacEmp_TextChanged" CssClass="col-2"></asp:TextBox>
                                                                <asp:TextBox ID="txtLugNacEmp" runat="server" AutoPostBack="True" Enabled="False" CssClass="col-7"></asp:TextBox>
                                                                <asp:Button ID="btnBuscaLugarNaci" runat="server" Text="..." OnClick="btnBuscaLugarNaci_Click" />
                                                                <input id="hidCodLConyu" type="hidden" /><input id="hidNomLConyu" type="hidden" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label27" runat="server" Text="Estado Civil:"></asp:Label>
                                                            </div>
                                                            <div class="col-3">
                                                                <asp:TextBox ID="txtEstadoCivil" runat="server" AutoPostBack="True" OnTextChanged="txtEstadoCivil_TextChanged" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                                <asp:DropDownList ID="ddlEstadoCivil" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlEstadoCivil_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList></td>
                                                            </div>
                                                            <div class="col-2">
                                                                <asp:Label ID="Label28" runat="server" Text="Genero:"></asp:Label>
                                                            </div>
                                                            <div class="col-3">
                                                                <asp:RadioButton ID="rdMascEmp" runat="server" Checked="True" CssClass="txt-small" GroupName="GeneroEmpleado" Text="Masculino" />
                                                                <asp:RadioButton ID="rdFemEmp" runat="server" GroupName="GeneroEmpleado" CssClass="txt-small" Text="Femenino" /></td>
                                                            </div>
                                                        </div>

                                                    </div>
                                                </div>
                                                <div class="col-4 caja">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-4">
                                                            <asp:Label ID="Label29" runat="server" Text="Tipo Sangre:"></asp:Label>
                                                        </div>
                                                        <div class="col-6">
                                                            <asp:TextBox ID="txtTipoSangreEmp" runat="server" CssClass="col-2"></asp:TextBox><asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator8"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Tipo Sangre es requerido..."
                                                                ControlToValidate="txtTipoSangreEmp"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                    </div>
                                                    <div class="caja col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-3 flex flex-just-center">
                                                            <asp:Label ID="Label30" runat="server" Text="Habilidades Especiales:"></asp:Label>
                                                            <br />
                                                            <asp:CheckBox ID="chkHabEspeciales" runat="server" AutoPostBack="true" OnCheckedChanged="chkHabEspeciales_CheckedChanged" />
                                                        </div>
                                                        <div class="col-3 flex flex-just-center">
                                                            <asp:Label ID="Label191" runat="server" Text="Sustituto"></asp:Label>
                                                            <br />
                                                            <asp:CheckBox ID="chkSustituto" runat="server" AutoPostBack="true" OnCheckedChanged="chkSustituto_CheckedChanged" />
                                                        </div>
                                                        <div class="col-3 flex flex-just-center"  style="margin-top: 5px">
                                                            <asp:Label ID="Label192" runat="server" Text="Discapacidad"></asp:Label>
                                                            <br />
                                                            <asp:CheckBox ID="chkDiscapacidad" runat="server" AutoPostBack="true" OnCheckedChanged="chkDiscapacidad_CheckedChanged" />
                                                        </div>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center"  style="margin-top: 5px">
                                                        <div class="col-4">
                                                            <asp:Label ID="Label41" runat="server" Text="Nivel Instrucción:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:DropDownList ID="ddlInstruccionEmp" runat="server" AutoPostBack="True" CssClass="col-9" OnSelectedIndexChanged="ddlInstruccionEmp_SelectedIndexChanged"></asp:DropDownList>
                                                        </div>
                                                    </div> 
                                                     <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center"  style="margin-top: 5px">
                                                        <div class="col-4">
                                                            <asp:Label ID="Label43" runat="server" Text="Profesión:"></asp:Label>
                                                        </div>
                                                        <div class="col-6">
                                                            <asp:DropDownList ID="ddlProfesionEmp" runat="server" AutoPostBack="True" CssClass="col-9" OnSelectedIndexChanged="ddlProfesionEmp_SelectedIndexChanged"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-4">
                                                            <asp:Label ID="Label48" runat="server" Text="Cargar Familiares:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtCargasFamiliares" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                            <asp:Label runat="server" ID="lblCargasFamiliares" Visible="false"></asp:Label>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" TargetControlID="txtCargasFamiliares"
                                                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCargasFamiliares">
                                                            </asp:FilteredTextBoxExtender>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator14"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Cargas familiares es requerido..."
                                                                ControlToValidate="txtCargasFamiliares"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <%--nuevo--%>
                                             
                                                <div class="col-10 caja">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="lblCodDepartamento" runat="server" Text="Codigo Departamento:"></asp:Label>
                                                        </div>
                                                        <div class="col-5">
                                                            <asp:DropDownList runat="server" ID="ddlCodDep" CssClass="col-9" OnSelectedIndexChanged="ddlCodDep_SelectedIndexChanged"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div id="divNumeroCarnet" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label45" runat="server" Text="# Carnet Conadis:"></asp:Label>
                                                        </div>
                                                        <div class="col-5">
                                                            <asp:TextBox ID="txtNumCarConadis" runat="server" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div id="divTipoDiscapacidad" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label35" runat="server" Text="Tipo Discapacidad:"></asp:Label>
                                                        </div>
                                                        <div class="col-5">
                                                            <asp:TextBox ID="txtTipoDiscapacidad" runat="server" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div id="divPorcentajeDiscapacidad" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label193" runat="server" Text="Porcentaje Discapacidad"></asp:Label>
                                                        </div>
                                                        <div class="col-5">
                                                            <asp:TextBox ID="txtPorceDiscapacidad" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div id="divIDSustituto" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label194" runat="server" Text="ID Sustituto:"></asp:Label>
                                                        </div>
                                                        <div class="col-5">
                                                            <asp:TextBox ID="txtIDSustituto" CssClass="col-9" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div id="divNombreSustituto" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label195" runat="server" Text="Nombre Sustituto:"></asp:Label>
                                                        </div>
                                                        <div class="col-5">
                                                            <asp:TextBox ID="txtNombreSustituto" CssClass="col-9" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                  </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel> 
                                    
                                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="DIRECCIÓN">
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-5 caja">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label55" runat="server" Text="Lugar:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtCodDirEmpleado" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                            <asp:TextBox ID="txtDescDirEmpleado" runat="server" Enabled="False" CssClass="col-7"></asp:TextBox>
                                                            <asp:Button ID="btnBuscaLugarDir" runat="server" Text="..." OnClick="btnBuscaLugarDir_Click" />
                                                            <input id="hidCodL" type="hidden" />
                                                            <input id="hidNomL" type="hidden" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label56" runat="server" Text="Calle Principal:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtCallePrincipalEmp" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator19"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Calle Principal es requerido..."
                                                                ControlToValidate="txtCallePrincipalEmp"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label57" runat="server" Text="Calle Secundaria:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtCalleSecEmp" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator20"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Calle Secundaria es requerido..."
                                                                ControlToValidate="txtCalleSecEmp"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label58" runat="server" Text="# Casa:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtNumCasaEmp" OnPlaceHolder="S/N" runat="server" CssClass="col-2"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="col-5 caja">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label62" runat="server" Text="Residencia:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:DropDownList ID="ddlTipoPropiedadVive" runat="server" CssClass="col-9" OnSelectedIndexChanged="ddlTipoPropiedadVive_SelectedIndexChanged"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label59" runat="server" Text="Sector:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtSector" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator23"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Sector es requerido..."
                                                                ControlToValidate="txtSector"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label3" runat="server" Text="Tipo Tiempo: "></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:DropDownList ID="ddlTipoTiempo" runat="server" CssClass="col-9" OnSelectedIndexChanged="ddlTipoTiempo_SelectedIndexChanged"></asp:DropDownList>
                                                        </div>

                                                        <div class="col-2">
                                                            <asp:Label ID="Label61" runat="server" Text="Barrio:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtBarrioEmp" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator24"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Barrio es requerido..."
                                                                ControlToValidate="txtBarrioEmp"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        
                                                        <div class="col-2">
                                                            <asp:Label ID="Label63" runat="server" Text="Referencia:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtReferencia" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator22"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Referencia es requerido..."
                                                                ControlToValidate="txtReferencia"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label60" runat="server" Text="Tiempo de Residencia:"></asp:Label>

                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtTiempoResidencia" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtTiempoResidencia"
                                                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTiempoResidencia">
                                                            </asp:FilteredTextBoxExtender>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator21"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Tiempo Residencia es requerido..."
                                                                ControlToValidate="txtTiempoResidencia"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label64" runat="server" Text="Latitud:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtLatitud" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator25"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Latitud es requerido..."
                                                                ControlToValidate="txtLatitud"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label65" runat="server" Text="Longitud:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtLongitud" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator26"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Longitud es requerido..."
                                                                ControlToValidate="txtLongitud"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>

                                    <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="CONTACTO">
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-just-center">
                                                <div class="col-5 caja">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                                        <div class="col-4">
                                                            <asp:Label ID="Label66" runat="server" Text="Teléfono Convencional:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtTlfConv" runat="server" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                                        <div class="col-4">
                                                            <asp:Label ID="Label67" runat="server" Text="Celular 1:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtCel1" runat="server" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                                        <div class="col-4">
                                                            <asp:Label ID="Label68" runat="server" Text="Celular 2:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtCel2" runat="server" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                                        <div class="col-4">
                                                            <asp:Label ID="Label69" runat="server" Text="E-mail:"></asp:Label>
                                                        </div>
                                                        <div class="col-4">
                                                            <asp:TextBox ID="txtEmail" runat="server" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                </asp:TabContainer>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatPersonales">DATOS LABORALES</div>
                            <div class="acordeon-content">
                                <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="400px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="PERSONAL">
                                        <ContentTemplate> 
                                           
                                            <div class="col-10 flex flex-wrap"> 
                                                 <%--nuevo--%>

                                                <div class="col-5 caja">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-3">
                                                            <asp:Label ID="Label33" runat="server" Text="Sucursal Labora:"></asp:Label>
                                                        </div>
                                                        <div class="col-6">
                                                            <asp:TextBox ID="txtCodigoSucursalLabora" CssClass="col-2" runat="server"></asp:TextBox>
                                                            <asp:DropDownList ID="ddlSucursalLabora" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursalLabora_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-3">
                                                            <asp:Label ID="Label190" runat="server" Text="Cargo Jefe Inmediato:"></asp:Label>
                                                        </div>
                                                        <div class="col-6">
                                                            <asp:TextBox ID="txtCodigoJefeInmediato" CssClass="col-2" runat="server"></asp:TextBox>
                                                            <asp:DropDownList ID="ddlJefeInmediato" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlJefeInmediato_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label196" runat="server" Text="Fecha Selección:"></asp:Label>
                                                        </div>
                                                        <div class="col-3 flex flex-align-content-center flex-align-items-center">
                                                            <asp:TextBox ID="txtFechaSeleccion" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                            <asp:MaskedEditExtender
                                                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaSeleccion" Mask="99/99/9999" MessageValidatorTip="true"
                                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                            <asp:ImageButton ID="ImgFS" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                            <asp:CalendarExtender ID="txtFechaSeleccion_CalendarExtender" PopupButtonID="ImgFS" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaSeleccion" />
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label197" runat="server" Text="Fecha Reclutamiento:"></asp:Label>
                                                        </div>
                                                        <div class="col-3 flex flex-align-content-center flex-align-items-center">
                                                            <asp:TextBox ID="txtFechaReclutamiento" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                            <asp:MaskedEditExtender
                                                                ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaReclutamiento" Mask="99/99/9999" MessageValidatorTip="true"
                                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                            <asp:ImageButton ID="ImgFR" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                            <asp:CalendarExtender ID="txtFechaReclutamiento_CalendarExtender1" PopupButtonID="ImgFR" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaReclutamiento" />
                                                        </div>
                                                    </div>
                                                     <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label36" runat="server" Text="Fecha Ingreso:"></asp:Label>
                                                        </div>
                                                         <div class="col-7 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                             <asp:TextBox ID="txtFechaIngreso" runat="server" CssClass="col-3" Font-Bold="False"></asp:TextBox>
                                                             <asp:MaskedEditExtender
                                                                 ID="MaskedEditExtender16" runat="server" TargetControlID="txtFechaIngreso" Mask="99/99/9999" MessageValidatorTip="true"
                                                                 OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                                 InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                             <asp:ImageButton ID="imgFecIngre" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                             <asp:CalendarExtender ID="CalendarExtender9" PopupButtonID="imgFecIngre" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIngreso" />

                                                             <%--<cc1:DatePicker runat="server" TextCssClass="" CalendarDate="" ID="txtFecIngreso" CssClass="TextBox,col-4"></cc1:DatePicker>--%>
                                                             <asp:RequiredFieldValidator
                                                                 ID="RequiredFieldValidator9"
                                                                 runat="server"
                                                                 Text="*"
                                                                 ForeColor="Red"
                                                                 ErrorMessage="Fecha Ingreso es requerido..."
                                                                 ControlToValidate="txtFechaIngreso"
                                                                 ValidationGroup="empleados"
                                                                 SetFocusOnError="True"
                                                                 Display="Dynamic" />
                                                         </div>
                                                     </div>

                                                    <div class="col-10" style="margin-top: 5px; border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="Label37" runat="server" Text="Datos de Salida" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-4">
                                                            <asp:Label ID="Label38" runat="server" Text="Fecha Salida:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtFechaSalida" runat="server" CssClass="col-8"></asp:TextBox>
                                                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                                            <asp:MaskedEditExtender
                                                                ID="MaskFechaI" runat="server" TargetControlID="txtFechaSalida" Mask="99/99/9999" MaskType="Date"
                                                                InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" BehaviorID="_content_MaskFechaI" Century="2000" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" />
                                                            <asp:CalendarExtender ID="txtFechaSalida_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaSalida" BehaviorID="_content_txtFechaSalida_CalendarExtender" />
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:LinkButton ID="lnkVerHistorial" runat="server" OnClick="lnkVerHistorial_Click">Ver Historial</asp:LinkButton>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-4">
                                                            <asp:Label ID="Label39" runat="server" Text="Motivo Salida:"></asp:Label>
                                                        </div>
                                                        <div class="col-6">
                                                            <asp:TextBox ID="txtMotivoSalida" runat="server" CssClass="col-9" Height="60px" TextMode="MultiLine"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-4"></div>
                                                        <div class="col-6"></div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                                        <asp:RadioButtonList ID="rblActualizaFechaSalida" runat="server" CssClass="txt-small" AutoPostBack="True" OnSelectedIndexChanged="rblActualizaFechaSalida_SelectedIndexChanged" RepeatDirection="Horizontal">
                                                            <asp:ListItem Value="ACTUALIZAR">Actualizar</asp:ListItem>
                                                            <asp:ListItem>Eliminar</asp:ListItem>
                                                        </asp:RadioButtonList>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label47" runat="server" Text="Observaciones:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtObservacion" runat="server" CssClass="col-9" Height="50px" TextMode="MultiLine"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                </div>
                                                <div class="col-5 caja"> 
                                                     <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label40" runat="server" Text="Tipo de Empleado:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:DropDownList ID="ddlTipoEmpleado" runat="server" CssClass="col-9" OnSelectedIndexChanged="ddlTipoEmpleado_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                                                        </div>
                                                    </div> 
                                                     <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label42" runat="server" Text="Código Estado:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:DropDownList ID="ddlCodigoEstadoEmp" runat="server" AutoPostBack="True" CssClass="col-9" OnSelectedIndexChanged="ddlCodigoEstadoEmp_SelectedIndexChanged"></asp:DropDownList>
                                                        </div>
                                                    </div>  
                                                     <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label44" runat="server" Text="Código Cargo:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtCodigoCargo" runat="server" CssClass="col-2" ToolTip="Numerico" OnTextChanged="txtCodigoCargo_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            <asp:TextBox ID="txtNombreCargo" runat="server" CssClass="col-7" Enabled="False"></asp:TextBox>
                                                            <asp:Button ID="btnBuscaCargo" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscaCargo_Click" />
                                                            <input id="hidCodCAR" type="hidden" />
                                                            <input id="hidNomCAR" type="hidden" />
                                                            <input id="hidRemu" type="hidden" />
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator11"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Codigo Cargo es requerido..."
                                                                ControlToValidate="txtCodigoCargo"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                    </div> 

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px"> 
                                                         <div class="col-2">
                                                            <asp:Label ID="Label225" runat="server" Text="Es cargo vinculado:"></asp:Label>
                                                        </div>
                                                          <div class="col-1">  
                                                            <input id="hidEsVinculado" type="hidden" />
                                                             <asp:TextBox ID="txtAuxVinculado" runat="server" Style="display: none"></asp:TextBox>
                                                            <asp:Button ID="auxButVinculado" runat="server" Style="display: none" OnClick="auxButVinculado_Click" />
                                                            <asp:CheckBox ID="chkEsVinculado" CssClass="col-2 txt-align-left" runat="server" Enabled="false"></asp:CheckBox>
                                                        </div>  

                                                        <div class="col-2">
                                                            <asp:Label ID="Label237" runat="server" Text="Tipo Cargo:"></asp:Label>
                                                        </div>
                                                        <div class="col-5">

                                                            <input id="hidTipoCargo" type="hidden" />
                                                            <asp:TextBox ID="txtTipoCargo" runat="server" Text="" Enabled="false"></asp:TextBox>
                                                        </div>
                                                    </div> 
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center"  style="margin-top: 5px"> 
                                                        <div class="col-5">
                                                            <asp:Label ID="lblAplicaBonificacion" runat="server">Aplica bonificacion por formacion</asp:Label>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:CheckBox ID="chckAplicaBonificacion" runat="server" OnCheckedChanged="chckAplicaBonificacion_CheckedChanged" AutoPostBack="true"></asp:CheckBox>
                                                        </div>
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="lblBE" runat="server" Text="Bonificacion Educacion:"></asp:Label>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:DropDownList ID="ddlBonificacionEduacion" CssClass="col-9" runat="server">
                                                                <asp:ListItem Value="0" Selected="True">0</asp:ListItem>
                                                                <asp:ListItem Value="40">40</asp:ListItem>
                                                                <asp:ListItem Value="50">50</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div> 
                                                         <div class="col-2">
                                                            <asp:Label ID="lblBonificacionResponsabilidad" runat="server" Text="Bonificacion Responsabilidad:"></asp:Label>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:TextBox ID="txtBonificacionResponsabilidad" runat="server" >0</asp:TextBox>
                                                        </div>
                                                    </div> 

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">  
                                                        
                                                         <div class="col-2">
                                                            <asp:Label ID="Label46" runat="server" Text="Sueldo:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtSueldoEmp" Enabled="false" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtSueldoEmp"
                                                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtInteresMora">
                                                            </asp:FilteredTextBoxExtender>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator13"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Sueldo es requerido..."
                                                                ControlToValidate="txtSueldoEmp"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div> 
                                                    </div>
                                                   
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label49" runat="server" Text="% Aporte IESS:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtPorcIess" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtPorcIess"
                                                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtPorcIess">
                                                            </asp:FilteredTextBoxExtender>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator17"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Porcentaje Aporte IESS es requerido..."
                                                                ControlToValidate="txtPorcIess"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div> 
                                                        <div class="col-2">
                                                            <asp:Label ID="Label229" runat="server" Text="Actividad Cargo IESS:"></asp:Label>
                                                        </div> 
                                                        <div class="col-3">
                                                            <asp:DropDownList ID="ddlActividadCargoIEES" runat="server" AutoPostBack="True" CssClass="col-9"></asp:DropDownList>
                                                        </div> 
                                                    </div>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label52" runat="server" Text="Base IESS:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtBaseIess" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" TargetControlID="txtBaseIess"
                                                                FilterType="Custom, Numbers" runat="server" ValidChars="." BehaviorID="_content_FilteredTextBoxExtender3_txtBaseIess">
                                                            </asp:FilteredTextBoxExtender>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator16"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Base IESS es requerido..."
                                                                ControlToValidate="txtBaseIess"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div> 
                                                        <div class="col-2">
                                                            <asp:Label ID="Label54" runat="server" Text="Aporte IESS:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:CheckBox ID="chkAportaIess" runat="server" />
                                                        </div>
                                                    </div> 

                                                    
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-3">
                                                            <asp:Label ID="Label228" runat="server" Text="Tipo de Contrato:"></asp:Label>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:DropDownList runat="server" ID="ddlTipoContrato">

                                                                <asp:ListItem Value="CI" Selected="True">CONTRATO INDEFINIDO</asp:ListItem>
                                                                <asp:ListItem Value="CEE">CONTRATO ESPECIAL EMERGENTE</asp:ListItem>
                                                                <asp:ListItem Value="CJ">CONTRATO JOVEN</asp:ListItem>
                                                                <asp:ListItem Value="CEC">CONTRATO EVENTUAL CONTINUO</asp:ListItem>
                                                                <asp:ListItem Value="CED">CONTRATO EVENTUAL DISCONTINUO</asp:ListItem>
                                                                <asp:ListItem Value="CJPP">CONTRATO DE JORNADA PARCIAL PERMANENTE</asp:ListItem>
                                                                <asp:ListItem Value="CO">CONTRATO OCASIONAL</asp:ListItem>
                                                                <asp:ListItem Value="CE">CONTRATO EVENTUAL</asp:ListItem>
                                                                <asp:ListItem Value="">SIN VALOR</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>  

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label53" runat="server" Text="Liquida Soc. Conyugal:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:CheckBox ID="chkLiqSocCony0" runat="server" OnCheckedChanged="chkLiqSocCony_CheckedChanged" />
                                                        </div>
                                                    </div>
                                                </div>

                                            <%--nuevo--%>
                                                <div class="col-5 caja" style=" display:none">
                                                   
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label50" runat="server" Text="Nucleo Familiar:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtNucleoFamiliar" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" TargetControlID="txtNucleoFamiliar"
                                                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtNucleoFamiliar">
                                                            </asp:FilteredTextBoxExtender>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator15"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Nucleo Familiar es requerido..."
                                                                ControlToValidate="txtNucleoFamiliar"
                                                                ValidationGroup="empleados"
                                                                SetFocusOnError="True"
                                                                Display="Dynamic" />
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label51" runat="server" Text="Fecha Ini.Vive:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <cc1:DatePicker ID="txtFecIniViveEmp" runat="server" CalendarDate="" TextCssClass="" CssClass="cajasFechas" />
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" ControlToValidate="txtFecIniViveEmp" Display="Dynamic" ErrorMessage="Fecha Ini. Vive es requerido..." ForeColor="Red" Text="*" ValidationGroup="empleados" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                </asp:TabContainer>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatConyugue">DATOS CONYUGE</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-5 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label70" runat="server" Text="Tipo ID:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtTipoIdCony" runat="server" AutoPostBack="True" OnTextChanged="txtTipoIdCony_TextChanged" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                <asp:DropDownList ID="ddlTipoIdCony" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoIdCony_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label71" runat="server" Text="Numero ID:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtNumIdCony" runat="server" OnTextChanged="txtNumIdCony_TextChanged" AutoPostBack="True" CssClass="col-4"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label72" runat="server" Text="Nombres:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtNombresCony" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label73" runat="server" Text="Apellidos:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtApellidosCony" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label74" runat="server" Text="Lugar Nacimiento:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodDirConyuge" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                                <asp:TextBox ID="txtDescDirConyuge" runat="server" Enabled="False" CssClass="col-7"></asp:TextBox>
                                                <asp:Button ID="btnBuscarLugNaciCony" runat="server" Text="..." OnClick="btnBuscarLugNaciCony_Click" />
                                                <input id="hidCodLP" type="hidden" />
                                                <input id="hidNomLP" type="hidden" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label75" runat="server" Text="Fecha Nacimiento:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <cc1:DatePicker ID="txtFecNacCony" runat="server" CalendarDate="" TextCssClass="" CssClass="cajasFechas" />
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label76" runat="server" Text="Genero:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:RadioButton ID="rdMasCony" runat="server" GroupName="rdGeneroCony" Text="Masculino" CssClass="txt-small" />
                                                <asp:RadioButton ID="rdFemCony" runat="server" Checked="True" GroupName="rdGeneroCony" CssClass="txt-small" Text="Femenino" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-5 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label77" runat="server" Text="Nivel de Instrucción:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtInstruccionCony" runat="server" AutoPostBack="True" OnTextChanged="txtInstruccionCony_TextChanged" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                <asp:DropDownList ID="ddlInstruccionCony" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlInstruccionCony_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label82" runat="server" Text="Cargo:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtCargoCony" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div> 


                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label78" runat="server" Text="Profesión:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtProfCony" runat="server" AutoPostBack="True" OnTextChanged="txtProfCony_TextChanged" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                <asp:DropDownList ID="ddlProfCony" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlProfCony_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label83" runat="server" Text="Ingresos:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtIngresosCony" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtIngresosCony"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtIngresosCony">
                                                </asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label79" runat="server" Text="Trabaja:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:CheckBox ID="chkTrabajaCony" runat="server" />
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label84" runat="server" Text="Fecha Ini.Trabajo:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <cc1:DatePicker ID="txtFecIniTrabajaCony" runat="server" CalendarDate="" TextCssClass="" CssClass="cajasFechas" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label80" runat="server" Text="Lugar:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtLugTrabCony" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label85" runat="server" Text="Fecha Fin Trabajo:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <cc1:DatePicker ID="txtFecFinTrabajaCony" runat="server" CalendarDate="" TextCssClass="" CssClass="cajasFechas" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label81" runat="server" Text="Cod.Ocupación:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtCodOcupacionCony" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label86" runat="server" Text="Separacición de Bienes:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:CheckBox ID="chkSeparacionBienesCony" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatEstudios">ESTUDIOS</div>
                            <div class="acordeon-content">
                                <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="2" Height="420px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                                    <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="ESTUDIOS BÁSICOS">
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-5 caja">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="Label87" runat="server" Text="Primaria" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label89" runat="server" Text="Institución:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtNombrePrimaria" runat="server" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label90" runat="server" Text="Lugar:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtCodLugarPrimaria" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                            <asp:TextBox ID="txtDescLugarPrimaria" runat="server" Enabled="False" CssClass="col-7"></asp:TextBox>
                                                            <asp:Button ID="btnLugarInsPrimaria" runat="server" Text="..." OnClick="btnLugarInsPrimaria_Click" />
                                                            <input id="hidCodLPrim" type="hidden" />
                                                            <input id="hidNomLPrim" type="hidden" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label91" runat="server" Text="Fecha Inicia:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <cc1:DatePicker ID="txtFecIniPrimaria" runat="server" CalendarDate="" TextCssClass="" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label92" runat="server" Text="Fecha Termina:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <cc1:DatePicker ID="txtFecFinPrimaria" runat="server" CalendarDate="" TextCssClass="" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label93" runat="server" Text="Observaciones:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtObservacionPrimaria" runat="server" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-5 caja">
                                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                        <asp:Label ID="Label88" runat="server" Text="Secundaria" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label5" runat="server" Text="Institución:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtNombreSecundaria" runat="server" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label94" runat="server" Text="Lugar:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtCodLugarSecundaria" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                            <asp:TextBox ID="txtDescLugarSecundaria" runat="server" Enabled="False" CssClass="col-7"></asp:TextBox>
                                                            <asp:Button ID="btnLugarInsSecu" runat="server" Text="..." OnClick="btnLugarInsSecu_Click" />
                                                            <input id="hidCodLSecu" type="hidden" />
                                                            <input id="hidNomLSecu" type="hidden" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label6" runat="server" Text="Título:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtTituloSecundaria" runat="server" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label95" runat="server" Text="Fecha Inicia:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <cc1:DatePicker ID="txtFecIniSecundaria" runat="server" CalendarDate="" TextCssClass="" />
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label96" runat="server" Text="Fecha Termina:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <cc1:DatePicker ID="txtFecFinSecundaria" runat="server" CalendarDate="" TextCssClass="" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label97" runat="server" Text="Observaciones:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtObservacionSecundaria" runat="server" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>

                                    <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="ESTUDIOS SUPERIORES">
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-5 caja">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label98" runat="server" Text="ID:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:Label ID="lblEstudiosSuperiores" runat="server" Visible="False"></asp:Label>
                                                            <asp:TextBox ID="txtIdEstudiosSuperiores" runat="server" CssClass="col-2"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator27"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Id es requerido..."
                                                                ControlToValidate="txtIdEstudiosSuperiores"
                                                                ValidationGroup="estudios"
                                                                SetFocusOnError="True"
                                                                Display="None" />
                                                            <asp:ValidatorCalloutExtender
                                                                ID="ValidatorCalloutExtender27"
                                                                runat="server"
                                                                BehaviorID="RequiredFieldValidator27_ValidatorCalloutExtender"
                                                                TargetControlID="RequiredFieldValidator27" Enabled="True">
                                                            </asp:ValidatorCalloutExtender>
                                                        </div>

                                                        <!--VACACIONES NUEVO FORMATO-->
                                                        <div class="col-2">
                                                            <asp:Label ID="Label247" runat="server" Text="Tipo de Estudios:"></asp:Label>
                                                        </div>

                                                        <div class="col-3">
                                                            <asp:DropDownList ID="ddlTipoEstudiosSup" CssClass="col-9" runat="server"></asp:DropDownList>
                                                        </div>
                                                        <!--FIN VACACIONES NUEVO FORMATO-->
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label99" runat="server" Text="Institución:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtInstitucionEstudiosSuperiores" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator28"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Institucion es requerido..."
                                                                ControlToValidate="txtInstitucionEstudiosSuperiores"
                                                                ValidationGroup="estudios"
                                                                SetFocusOnError="True"
                                                                Display="None" />
                                                            <asp:ValidatorCalloutExtender
                                                                ID="ValidatorCalloutExtender28"
                                                                runat="server"
                                                                BehaviorID="RequiredFieldValidator28_ValidatorCalloutExtender"
                                                                TargetControlID="RequiredFieldValidator28" Enabled="True">
                                                            </asp:ValidatorCalloutExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label100" runat="server" Text="Título:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtTituloUniversitario" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator31"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Título es requerido..."
                                                                ControlToValidate="txtTituloUniversitario"
                                                                ValidationGroup="estudios"
                                                                SetFocusOnError="True"
                                                                Display="None" />
                                                            <asp:ValidatorCalloutExtender
                                                                ID="ValidatorCalloutExtender31"
                                                                runat="server"
                                                                BehaviorID="RequiredFieldValidator31_ValidatorCalloutExtender"
                                                                TargetControlID="RequiredFieldValidator31" Enabled="True">
                                                            </asp:ValidatorCalloutExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label101" runat="server" Text="Tipo:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:DropDownList ID="ddlTipoTituloUniversitario" CssClass="col-5" runat="server">
                                                                <asp:ListItem>NACIONAL</asp:ListItem>
                                                                <asp:ListItem>EXTRANJERO</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label102" runat="server" Text="Reconocido por:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtTituloReconocidoPor" runat="server" ToolTip="Institucion que reconoce el título extranjero" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label103" runat="server" Text="Num.Registro:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtNumRegistroTituloUniversitario" runat="server" ToolTip="Numero de registro en el senescyt" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label104" runat="server" Text="Fecha Registro:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <cc1:DatePicker ID="txtFecRegistroTituloUniversitario" runat="server" CalendarDate="" TextCssClass="" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label105" runat="server" Text="Fecha Inicial:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <cc1:DatePicker ID="txtFechaIniciaUniversidad" runat="server" CalendarDate="" TextCssClass="" />
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label106" runat="server" Text="Fecha Final:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <cc1:DatePicker ID="txtFechaTerminaUnversidad" runat="server" CalendarDate="" TextCssClass="" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label107" runat="server" Text="Observaciones:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtObservacionUniversidad" runat="server" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                                        <div class="col-2 caja">
                                                            <asp:Button ID="btnNuevoEstSup" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoEstSup_Click" />
                                                        </div>
                                                        <div class="col-2 caja">
                                                            <asp:Button ID="btnAgregarEstSup" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarEstSup_Click" />
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-5 caja">
                                                    <asp:Label ID="lblNumGridUniversidad" runat="server" Visible="False"></asp:Label>
                                                    <asp:Panel ID="Panel8" runat="server" ScrollBars="Both" CssClass="tablaFija" Height="350px">
                                                        <asp:GridView ID="grdEstudiosSuperiores" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False" Width="100%" EmptyDataText="No hay datos.." OnRowCommand="grdEstudiosSuperiores_RowCommand">
                                                            <Columns>

                                                                <asp:TemplateField HeaderText="Id">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblIdGRDESTSUPE" Text='<%# Eval("ID") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <%--VACACIONES NUEVO FORMATO--%>
                                                                <asp:TemplateField HeaderText="Tipo Estudios Cod." Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTipoEstudiosCodSUPE" Text='<%# Eval("CODIGO_TIPO_EST_SUP") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Tipo Estudios">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTipoEstudiosDescripSUPE" Text='<%# Eval("DESCRIPCION_TIPO_EST") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <%--FIN VACACIONES NUEVO FORMATO--%>

                                                                <asp:TemplateField HeaderText="Título">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTituloGRDESTSUPE" Text='<%# Eval("TITULO") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Institucion">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInstitucionGRDESTSUPE" Text='<%# Eval("INSTITUCION") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Fec Ini.">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblFechaIncialGRDESTSUPE" Text='<%# Convert.ToDateTime(Eval("FECHA_INI")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Fec Termina">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblFechaFinalGRDESTSUPE" Text='<%# Convert.ToDateTime(Eval("FECHA_FIN")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Tipo">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTipoGRDESTSUPE" Text='<%# Eval("TIPO") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Registro">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblRegistroGRDESTSUPE" Text='<%# Eval("NUMERO_REGISTRO") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Fecha Regis.">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblFechaRegistroGRDESTSUPE" Text='<%# Convert.ToDateTime(Eval("FECHA_REGISTRO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Reco. Por">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblReconocidoPorGRDESTSUPE" Text='<%# Eval("RECONOCIDO_POR") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Observaciones">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblObservacionesGRDESTSUPE" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                                <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                                                    <ItemStyle ForeColor="Red" />
                                                                </asp:ButtonField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </asp:Panel>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>

                                    <asp:TabPanel ID="TabPanel6" runat="server" HeaderText="ESTUDIOS ADICIONALES">
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-5 caja">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label108" runat="server" Text="ID:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtIdEstudiosAdicionales" runat="server" CssClass="col-5"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator29"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Id es requerido..."
                                                                ControlToValidate="txtIdEstudiosAdicionales"
                                                                ValidationGroup="estudiosadi"
                                                                SetFocusOnError="True"
                                                                Display="None" />
                                                            <asp:ValidatorCalloutExtender
                                                                ID="ValidatorCalloutExtender29"
                                                                runat="server"
                                                                BehaviorID="RequiredFieldValidator29_ValidatorCalloutExtender"
                                                                TargetControlID="RequiredFieldValidator29" Enabled="True">
                                                            </asp:ValidatorCalloutExtender>
                                                        </div>

                                                        <div class="col-2">
                                                            <asp:Label ID="Label110" runat="server" Text="Tipo de Estudio:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:Label ID="lblEstudiosAdicionales" runat="server" Visible="False"></asp:Label>
                                                            <asp:DropDownList ID="ddlCodigoEstudioAdicional" runat="server" AutoPostBack="True" CssClass="col-9" OnSelectedIndexChanged="ddlCodigoEstudioAdicional_SelectedIndexChanged"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label109" runat="server" Text="Institución:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtNomInstitucionEstudiosAdicionales" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator30"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Institucion es requerido..."
                                                                ControlToValidate="txtNomInstitucionEstudiosAdicionales"
                                                                ValidationGroup="estudiosadi"
                                                                SetFocusOnError="True"
                                                                Display="None" />
                                                            <asp:ValidatorCalloutExtender
                                                                ID="ValidatorCalloutExtender30"
                                                                runat="server"
                                                                BehaviorID="RequiredFieldValidator30_ValidatorCalloutExtender"
                                                                TargetControlID="RequiredFieldValidator30" Enabled="True">
                                                            </asp:ValidatorCalloutExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label111" runat="server" Text="Título:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtTituloEstudiosAdicionales" runat="server" CssClass="col-9"></asp:TextBox>
                                                            <asp:RequiredFieldValidator
                                                                ID="RequiredFieldValidator32"
                                                                runat="server"
                                                                Text="*"
                                                                ForeColor="Red"
                                                                ErrorMessage="Título es requerido..."
                                                                ControlToValidate="txtTituloEstudiosAdicionales"
                                                                ValidationGroup="estudiosadi"
                                                                SetFocusOnError="True"
                                                                Display="None" />
                                                            <asp:ValidatorCalloutExtender
                                                                ID="ValidatorCalloutExtender32"
                                                                runat="server"
                                                                BehaviorID="RequiredFieldValidator32_ValidatorCalloutExtender"
                                                                TargetControlID="RequiredFieldValidator32" Enabled="True">
                                                            </asp:ValidatorCalloutExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label112" runat="server" Text="Tipo:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:DropDownList ID="ddlTipoEstudiosAdicionales" CssClass="col-4" runat="server">
                                                                <asp:ListItem>NACIONAL</asp:ListItem>
                                                                <asp:ListItem>EXTRANJERO</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <!--VACACIONES NUEVO FORMATO-->
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label116" runat="server" Text="Horas:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtHorasEstudiosAdicionales" runat="server" CssClass="col-4 txt-align-right"></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" TargetControlID="txtHorasEstudiosAdicionales"
                                                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtHorasEstudiosAdicionales">
                                                            </asp:FilteredTextBoxExtender>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label117" runat="server" Text="Puntos:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtPuntosEstudiosAdicionales" runat="server" ToolTip="Numero de puntos asignados al estudio para calculo de valores extra al sueldo" CssClass="col-4 txt-align-right"></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" TargetControlID="txtPuntosEstudiosAdicionales"
                                                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtPuntosEstudiosAdicionales">
                                                            </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display: none">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label113" runat="server" Text="Reconocido Por:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtReconocidoPorEstudiosAdicionales" runat="server" ToolTip="Institucion que reconoce el título extranjero" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <!--FIN VACACIONES NUEVO FORMATO-->

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label114" runat="server" Text="Num.Registro:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <asp:TextBox ID="txtNumRegistroEstudiosAdicionales" runat="server" ToolTip="Numero de registro en el senescyt" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label115" runat="server" Text="Fecha Registro:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <cc1:DatePicker ID="txtFechaRegistroEstudiosAdicionales" runat="server" CalendarDate="" TextCssClass="" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label118" runat="server" Text="Fecha Incia:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <cc1:DatePicker ID="txtFechaIniciaEstudiosAdicionales" runat="server" CalendarDate="" TextCssClass="" />
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label119" runat="server" Text="Fecha Termina:"></asp:Label>
                                                        </div>
                                                        <div class="col-3">
                                                            <cc1:DatePicker ID="txtFechaTerminaEstudiosAdicionales" runat="server" CalendarDate="" TextCssClass="" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label120" runat="server" Text="Observaciones:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtObservacionEstudiosAdicionales" runat="server" Height="60px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                                        <div class="col-2 caja">
                                                            <asp:Button ID="btnNuevoEstAdi" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevoEstAdi_Click" />
                                                        </div>
                                                        <div class="col-2 caja">
                                                            <asp:Button ID="btnAgregarEstAdi" runat="server" CssClass="col-10" Text="Agregar" OnClick="btnAgregarEstAdi_Click" />
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-5 caja">
                                                    <div style="display: none">
                                                        <asp:Label ID="lblNumGridEstudiosAdi" runat="server" Visible="False"></asp:Label>
                                                    </div>

                                                    <div class="col-10">
                                                        <asp:Panel ID="Panel9" runat="server" CssClass="tablaFija" ScrollBars="Both" Height="380px">
                                                            <asp:GridView ID="grdEstudiosAdicionales" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" EmptyDataText="No hay datos..." OnRowCommand="grdEstudiosAdicionales_RowCommand">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Id">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblIdGRDESTADI" Text='<%# Eval("ID") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Cod.Est.">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCodEstGRDESTADI" Text='<%# Eval("CODIGO_ESTUDIO") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Título">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblTituloGRDESTADI" Text='<%# Eval("TITULO") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Institucion">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblInstitucionGRDESTADI" Text='<%# Eval("INSTITUCION") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Fec.Ini.">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblFechaIniGRDESTADI" Text='<%# Convert.ToDateTime(Eval("FECHA_INI")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Fec.Ter.">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblFechaFinalGRDESTADI" Text='<%# Convert.ToDateTime(Eval("FECHA_FIN")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <%--VACACIONES NUEVO FORMATO--%>
                                                                    <asp:TemplateField HeaderText="Horas" Visible="false">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblNumHorasGRDESTADI" Text='<%# Eval("NUMERO_HORAS") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <%--FIN VACACIONES NUEVO FORMATO--%>

                                                                    <asp:TemplateField HeaderText="Tipo">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblTipoGRDESTADI" Text='<%# Eval("TIPO") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <%--VACACIONES NUEVO FORMATO--%>
                                                                    <asp:TemplateField HeaderText="Reco. por" Visible="false">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblRecoPorGRDESTADI" Text='<%# Eval("RECONOCIDO_POR") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <%--FIN VACACIONES NUEVO FORMATO--%>

                                                                    <asp:TemplateField HeaderText="Registro">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblRegistroGRDESTADI" Text='<%# Eval("NUMERO_REGISTRO") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Fecha Regis.">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblFechaRegistroGRDESTADI" Text='<%# Convert.ToDateTime(Eval("FECHA_REGISTRO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Observaciones">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblObservacionesGRDESTADI" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <%--VACACIONES NUEVO FORMATO--%>
                                                                    <asp:TemplateField HeaderText="Puntos" Visible="false">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblPuntosGRDESTADI" Text='<%# Eval("PUNTOS") %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <%--FIN VACACIONES NUEVO FORMATO--%>

                                                                    <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                                    <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                                                        <ItemStyle ForeColor="Red" />
                                                                    </asp:ButtonField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </asp:Panel>
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>

                                    <asp:TabPanel ID="TabPanel8" runat="server" HeaderText="CAPACITACIONES">
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-5 caja">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label248" runat="server" Text="ID:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtIdCapacitacion" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" TargetControlID="txtIdCapacitacion"
                                                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtIdCapacitacion">
                                                            </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label249" runat="server" Text="Institución:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtInstitucion" CssClass="col-9" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label250" runat="server" Text="Tema de capacitación:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtTemaCapacitacion" CssClass="col-9" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label251" runat="server" Text="Número de horas: "></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtNumeroHorasCap" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" TargetControlID="txtNumeroHorasCap"
                                                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtNumeroHorasCap">
                                                            </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label252" runat="server" Text="Fecha Inicio:"></asp:Label>
                                                        </div>
                                                        <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                            <asp:MaskedEditExtender
                                                                ID="MaskedEditExtender17" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                            <asp:ImageButton ID="imgFecIni" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgFecIni" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Label ID="Label253" runat="server" Text="Fecha Fin:"></asp:Label>
                                                        </div>
                                                        <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                            <asp:MaskedEditExtender
                                                                ID="MaskedEditExtender18" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                            <asp:ImageButton ID="imgFecFin" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="imgFecFin" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label254" runat="server" Text="Observaciones"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtObservacionesCap" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                                        <div class="col-2 caja">
                                                            <asp:Button ID="btnNuevoCap" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoCap_Click" />
                                                        </div>
                                                        <div class="col-2 caja">
                                                            <asp:Button ID="btnAgregarCap" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarCap_Click" />
                                                            <asp:Label ID="lblNewCapacitaciones" runat="server" Visible="false"></asp:Label>
                                                            <asp:Label ID="lblNumGRDCapacitacion" runat="server" Visible="false"></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="col-5 caja">
                                                    <asp:Panel ID="Panel11" runat="server" CssClass="tablaFija" ScrollBars="Both" Height="380px">
                                                        <asp:GridView ID="grdCapacitaciones" runat="server" AutoGenerateColumns="False" CssClass="table"
                                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                                            EmptyDataText="No hay datos..." OnRowCommand="grdCapacitaciones_RowCommand">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="ID">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblIDGRDCAP" Text='<%# Eval("ID_CAPACITACION") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Institución">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInstitucionGRDCAP" Text='<%# Eval("INSTITUCION") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Tema Capacitación">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTemaCapacitacionGRDCAP" Text='<%# Eval("TEMA_CAPACITACION") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Nro.Horas">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblNumeroHorasGRDCAP" Text='<%# Eval("NUMERO_HORAS") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Fecha Inicio">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblFechaIncioGRDCAP" Text='<%# Convert.ToDateTime(Eval("FECHA_INICIO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Fecha Fin">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblFechaFinGRDCAP" Text='<%# Convert.ToDateTime(Eval("FECHA_FIN")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Observaciones">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblObservacionesGRDCAP" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                                <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                                                    <ItemStyle ForeColor="Red" />
                                                                </asp:ButtonField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </asp:Panel>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                </asp:TabContainer>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatHitoLab">HISTORIAL LABORAL</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-9 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-1">
                                                <asp:Label ID="Label14" runat="server" Text="ID"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtIdHistorialLaboral" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator33"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Id es requerido..."
                                                    ControlToValidate="txtIdHistorialLaboral"
                                                    ValidationGroup="histolab"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender33"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator33_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator33" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label121" runat="server" Text="Empresa"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtEmpresaHistorialLaboral" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator34"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Empresa es requerido..."
                                                    ControlToValidate="txtEmpresaHistorialLaboral"
                                                    ValidationGroup="histolab"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender34"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator34_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator34" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label122" runat="server" Text="Contacto"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtContactoHistorialLaboral" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator36"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Contacto es requerido..."
                                                    ControlToValidate="txtContactoHistorialLaboral"
                                                    ValidationGroup="histolab"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender36"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator36_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator36" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-4">
                                                <asp:Label ID="Label123" runat="server" Text="Lugar"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodLugarEmpresaHistorialLaboral" runat="server" Enabled="False" ToolTip="Lugar de la empresa" CssClass="col-3"></asp:TextBox>
                                                <asp:TextBox ID="txtLugarEmpresaHistorialLaboral" runat="server" Enabled="False" ToolTip="Lugar de la empresa" CssClass="col-5"></asp:TextBox>
                                                <asp:Button ID="btnLuagarEmpresaHistolaboral" runat="server" Text="..." OnClick="btnLuagarEmpresaHistolaboral_Click" />
                                                <input id="hidCodLHistLab" type="hidden" />
                                                <input id="hidNomLHistLab" type="hidden" />
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator38"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Lugar es requerido..."
                                                    ControlToValidate="txtCodLugarEmpresaHistorialLaboral"
                                                    ValidationGroup="histolab"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender38"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator38_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator38" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label124" runat="server" Text="Teléfono"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTlfHistorialLaboral" runat="server" ToolTip="Telefono de la empresa" CssClass="col-10"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator35"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Telefono es requerido..."
                                                    ControlToValidate="txtTlfHistorialLaboral"
                                                    ValidationGroup="histolab"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender35"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator35_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator35" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-3">
                                                <asp:Label ID="Label125" runat="server" Text="Dirección"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtDirHistorialLaboral" runat="server" ToolTip="Direccion de la empresa" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator37"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Direccion es requerido..."
                                                    ControlToValidate="txtDirHistorialLaboral"
                                                    ValidationGroup="histolab"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender37"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator37_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator37" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label126" runat="server" Text="Cargo"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCargoHistorialLaboral" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-2 flex flex-align-content-center flex-align-items-center">
                                                <asp:Label ID="Label127" runat="server" Text="Fecha Ingreso"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtFechaIngresoHistorialLaboral" AutoPostBack="true" OnTextChanged="txtFechaIngresoHistorialLaboral_TextChanged" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender4" runat="server" TargetControlID="txtFechaIngresoHistorialLaboral" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImgFIL" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="ImgFIL" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIngresoHistorialLaboral" />
                                            </div>

                                            <div class="col-2 flex flex-align-content-center flex-align-items-center">
                                                <asp:Label ID="Label128" runat="server" Text="Fecha Salida"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtFechaSalidaHistorialLaboral" AutoPostBack="true" OnTextChanged="txtFechaSalidaHistorialLaboral_TextChanged" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                <asp:MaskedEditExtender
                                                    ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaSalidaHistorialLaboral" Mask="99/99/9999" MessageValidatorTip="true"
                                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                <asp:ImageButton ID="ImgFSL" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImgFSL" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaSalidaHistorialLaboral" />
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="lblTiempoLaboral" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-5">
                                                <asp:Label ID="Label129" runat="server" Text="Motivo de la Salida"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtMotivoSalidaHistorialLaboral" runat="server" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-5">
                                                <asp:Label ID="Label130" runat="server" Text="Observaciones"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtObservacionHistorialLaboral" runat="server" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                                <asp:Label ID="lblHistorialLaboral" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblNumGridHistoLab" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-1 caja">
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnNuevoHistoLaboral" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoHistoLaboral_Click" />
                                        </div>
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnAgregarHistoLaboral" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarHistoLaboral_Click" />
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10  caja">
                                    <asp:Panel ID="Panel10" runat="server" Height="200px" ScrollBars="Vertical" CssClass="tablaFija">
                                        <asp:GridView ID="grdHistorialLaboral" Width="100%" runat="server" AutoGenerateColumns="False"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table col-10" EmptyDataText="No hay datos..."
                                            OnRowCommand="grdHistorialLaboral_RowCommand">
                                            <Columns>

                                                <asp:TemplateField HeaderText="Id">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIdGRDHISLAB" Text='<%# Eval("ID") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Empresa">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEmpresaGRDHISLAB" Text='<%# Eval("NOMBRE_EMPRESA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Contacto">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblContactoGRDHISLAB" Text='<%# Eval("NOMBRE_CONTACTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Lugar Empresa">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLugarEmpresaGRDHISLAB" Text='<%# Eval("LUGAR_EMPRESA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Des.Lug.Empresa">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripLugarEmpresaGRDHISLAB" Text='<%# Eval("DESCRIP_LUGAR_EMPRESA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Dir.Emp.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDireccionEmpresaGRDHISLAB" Text='<%# Eval("DIRECCION_EMPRESA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Teléf.Emp.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTelefonoEmpresaGRDHISLAB" Text='<%# Eval("TELEFONO_EMPRESA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec.Ingre.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaIngresoGRDHISLAB" Text='<%# Convert.ToDateTime(Eval("FECHA_INGRESO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec.Salida">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaSalidaGRDHISLAB" Text='<%# Convert.ToDateTime(Eval("FECHA_SALIDA")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cargo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCargoGRDHISLAB" Text='<%# Eval("CARGO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Motivo Salida">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMotivoSalidaGRDHISLAB" Text='<%# Eval("MOTIVO_SALIDA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDHISLAB" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTiempoLaboralGRDHISLAB" Text='<%# Eval("TIEMPO_LABORAL") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                                    <ItemStyle ForeColor="Red" />
                                                </asp:ButtonField>
                                            </Columns>
                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatRefPersonales">REFERENCIAS PERSONALES</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-9 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-1">
                                                <asp:Label ID="Label15" runat="server" CssClass="etiquetaLabel" Text="ID"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtIdRefPersonales" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator40"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="ID es requerido..."
                                                    ControlToValidate="txtIdRefPersonales"
                                                    ValidationGroup="refper"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender40"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator40_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator40" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label131" runat="server" Text="Identificación"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtIdentificacionRefernciasPersonales" runat="server" ToolTip="Número de identificación" AutoPostBack="True" OnTextChanged="txtIdentificacionRefernciasPersonales_TextChanged" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator39"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Identificacion es requerido..."
                                                    ControlToValidate="txtIdentificacionRefernciasPersonales"
                                                    ValidationGroup="refper"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender39"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator39_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator39" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label132" runat="server" Text="Apellido Paterno"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtApePatReferenciasPersonales" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator41"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Apellido Paterno es requerido..."
                                                    ControlToValidate="txtApePatReferenciasPersonales"
                                                    ValidationGroup="refper"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender41"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator41_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator41" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label133" runat="server" Text="Apellido Materno"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtApeMatReferenciasPersonales" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label134" runat="server" Text="Nombres"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtNombresReferenciasPersonales" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator42"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Nombres es requerido..."
                                                    ControlToValidate="txtNombresReferenciasPersonales"
                                                    ValidationGroup="refper"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender42"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator42_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator42" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label135" runat="server" Text="Parentesco"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlCodParentesco" runat="server" AutoPostBack="True" CssClass="col-9" OnSelectedIndexChanged="ddlCodParentesco_SelectedIndexChanged"></asp:DropDownList>
                                                <asp:Label ID="lblRefPersonales" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblNumGridRefPers" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label136" runat="server" Text="Domicilio"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtDomicilioReferenciasPersonales" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator43"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Domicilio es requerido..."
                                                    ControlToValidate="txtDomicilioReferenciasPersonales"
                                                    ValidationGroup="refper"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender43"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator43_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator43" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label137" runat="server" Text="Teléfono"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTelefonoReferenciasPersonales" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator44"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Telefono es requerido..."
                                                    ControlToValidate="txtTelefonoReferenciasPersonales"
                                                    ValidationGroup="refper"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender44"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator44_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator44" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label138" runat="server" Text="Lugar de Trabajo:"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodLugTrabReferenciasPersonales" runat="server" CssClass="col-3" Enabled="False"></asp:TextBox>
                                                <asp:TextBox ID="txtLugTrabReferenciasPersonales" runat="server" CssClass="col-5" Enabled="False"></asp:TextBox>
                                                <asp:Button ID="btnAgregarRefPersonales" runat="server" Text="..." OnClick="btnAgregarRefPersonales_Click" />
                                                <input id="hidCodLREFPERS" type="hidden" />
                                                <input id="hidNomLREFPERS" type="hidden" />
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator45"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Lugar Trabajo es requerido..."
                                                    ControlToValidate="txtCodLugTrabReferenciasPersonales"
                                                    ValidationGroup="refper"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender45"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator45_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator45" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label139" runat="server" Text="Teléf.Trabajo"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTelefonoTrabajoReferenciasPersonales" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label140" runat="server" Text="Observaciones"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtObservacionReferenciasPersonales" runat="server" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-1 caja">
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnNuevoRefPersonal" runat="server" Text="Nuevo" OnClick="btnNuevoRefPersonal_Click" CssClass="col-10" />
                                        </div>

                                        <div class="col-10 caja">
                                            <asp:Button ID="btnAgregarRefPersonal" runat="server" Text="Agregar" OnClick="btnAgregarRefPersonal_Click" CssClass="col-10" />
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 caja">
                                    <div style="max-height: 200px;" class="col-10 scroll-y tablaFija">
                                        <asp:GridView ID="grdReferenciasPersonales" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table col-10" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay datos..." OnRowCommand="grdReferenciasPersonales_RowCommand">
                                            <Columns>

                                                <asp:TemplateField HeaderText="ID">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIdGRDREFPERSONAL" Text='<%# Eval("ID") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Identificacion">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIdentiGRDREFPERSONAL" Text='<%# Eval("NUMERO_IDENTIFICACION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Ape.Pat.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblApePatGRDREFPERSONAL" Text='<%# Eval("APELLIDO_PAT") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Ape.Mat.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblApeMatGRDREFPERSONAL" Text='<%# Eval("APELLIDO_MAT") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nombres">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombresGRDREFPERSONAL" Text='<%# Eval("NOMBRES") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Domicilio">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDomicilioGRDREFPERSONAL" Text='<%# Eval("DOMICILIO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Telefono">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTelefonoGRDREFPERSONAL" Text='<%# Eval("TELEFONO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod. Paren.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodParentescoGRDREFPERSONAL" Text='<%# Eval("CODIGO_PARENTESCO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Lugar Trabajo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLugarTrabajoGRDREFPERSONAL" Text='<%# Eval("LUGAR_TRABAJO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Des.Lugar Trabajo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescLugarTrabajoGRDREFPERSONAL" Text='<%# Eval("DESCRIP_LUGAR_TRABAJO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Teléf.Trab.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTelefonoTrabajoGRDREFPERSONAL" Text='<%# Eval("TELEFONO_TRAB") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDREFPERSONAL" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                                    <ItemStyle ForeColor="Red" />
                                                </asp:ButtonField>
                                            </Columns>
                                            <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatHijos">DATOS HIJOS</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-9 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-1">
                                                <asp:Label ID="Label16" runat="server" CssClass="etiquetaLabel" Text="ID"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtIDHijos" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator46"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="ID es requerido..."
                                                    ControlToValidate="txtIDHijos"
                                                    ValidationGroup="hijos"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender46"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator46_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator46" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label141" runat="server" Text="Identificación"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtNumIdDatosHijos" runat="server" AutoPostBack="True" OnTextChanged="txtNumIdDatosHijos_TextChanged" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator47"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Identificacion es requerido..."
                                                    ControlToValidate="txtNumIdDatosHijos"
                                                    ValidationGroup="hijos"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender47"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator47_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator47" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label142" runat="server" Text="Apellido Paterno"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtApePatDatosHijos" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator48"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Apellido Paterno es requerido..."
                                                    ControlToValidate="txtApePatDatosHijos"
                                                    ValidationGroup="hijos"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender48"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator48_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator48" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label143" runat="server" Text="Apellido Materno"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtApeMatDatosHijos" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label144" runat="server" Text="Nombres"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtNombresDatosHijos" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator49"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Nombres es requerido..."
                                                    ControlToValidate="txtNombresDatosHijos"
                                                    ValidationGroup="hijos"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender49"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator49_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator49" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-5">
                                                <asp:Label ID="Label145" runat="server" Text="Lugar de Nacimiento"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodLugNacDatosHijos" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                <asp:TextBox ID="txtLugNacDatosHijos" runat="server" Enabled="False" CssClass="col-6"></asp:TextBox>
                                                <asp:Button ID="btnLugarNaciDatosHijos" runat="server" Text="..." OnClick="btnLugarNaciDatosHijos_Click" />
                                                <input id="hidCodLDH" type="hidden" />
                                                <input id="hidNomLDH" type="hidden" />
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator50"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Lugar Nacimiento es requerido..."
                                                    ControlToValidate="txtCodLugNacDatosHijos"
                                                    ValidationGroup="hijos"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender50"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator50_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator50" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label146" runat="server" Text="Fecha Nacimiento"></asp:Label>
                                                <br />
                                                <cc1:DatePicker ID="txtFecNacDatosHijos" runat="server" CalendarDate="" TextCssClass="" />
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator51"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Fecha Nacimiento es requerido..."
                                                    ControlToValidate="txtFecNacDatosHijos"
                                                    ValidationGroup="hijos"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender51"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator51_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator51" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label147" runat="server" Text="Observaciones"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtObservacionDatosHijos" runat="server" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                                <asp:Label ID="lblDatosHijos" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblNumGridDatosHijos" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-1 caja">
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnNuevoHijo" runat="server" Text="Nuevo" OnClick="btnNuevoHijo_Click" CssClass="col-10" />
                                        </div>
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnAgregarHijo" runat="server" Text="Agregar" OnClick="btnAgregarHijo_Click" CssClass="col-10" />
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10">
                                    <div style="max-height: 200px;" class="col-10 scroll-y tablaFija">
                                        <asp:GridView ID="grdDatosHijos" Width="100%" runat="server" CssClass="table col-10" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" OnRowCommand="grdDatosHijos_RowCommand" EmptyDataText="No hay datos...">
                                            <Columns>

                                                <asp:TemplateField HeaderText="ID">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIDGRDDATOSHIJOS" Text='<%# Eval("ID") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Numero de identificacion">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumIdentifiGRDDATOSHIJOS" Text='<%# Eval("NUMERO_IDENTIFICACION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Apellido Paterno">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblApellidoPatGRDDATOSHIJOS" Text='<%# Eval("APELLIDO_PAT") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Apellido Materno">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblApellidoMatGRDDATOSHIJOS" Text='<%# Eval("APELLIDO_MAT") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nombres">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombresGRDDATOSHIJOS" Text='<%# Eval("NOMBRES") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Lugar Nacimiento">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLugarNacimientoGRDDATOSHIJOS" Text='<%# Eval("LUGAR_NACIMIENTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descrip.Lugar Nacimiento">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescLugarNacimientoGRDDATOSHIJOS" Text='<%# Eval("DESCRIP_LUGAR_NACIMIENTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Nacimiento">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaNacimientoGRDDATOSHIJOS" Text='<%# Convert.ToDateTime(Eval("FECHA_NACIMIENTO")).ToString("dd/MM/yyyy")%>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDDATOSHIJOS" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                                    <ItemStyle ForeColor="Red" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatBienesInmu">BIENES INMUEBLES</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-9 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label148" runat="server" Text="Tipo de Bien Inmueble"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTipoBienInmueble" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator52"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Tipo Bien Inmueble es requerido..."
                                                    ControlToValidate="txtTipoBienInmueble"
                                                    ValidationGroup="inmueble"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender52"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator52_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator52" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label149" runat="server" Text="Número de Predio"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtNumPredioBienInmueble" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label150" runat="server" Text="Valor"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtValorBienInmueble" runat="server" ToolTip="Valor del Bien Inmueble" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" TargetControlID="txtValorBienInmueble"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorBienInmueble">
                                                </asp:FilteredTextBoxExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label151" runat="server" Text="Fecha Adquisición"></asp:Label>
                                                <br />
                                                <cc1:DatePicker ID="txtFechaAdquisicionBienInmueble" runat="server" CalendarDate="" TextCssClass="" />
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label152" runat="server" Text="Fecha Reg.Propiedad"></asp:Label>
                                                <br />
                                                <cc1:DatePicker ID="txtFechaRegistraPropiedad" runat="server" CalendarDate="" TextCssClass="" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-4">
                                                <asp:Label ID="Label153" runat="server" Text="Lugar"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodLugBienInmueble" runat="server" Enabled="False" CssClass="col-3"></asp:TextBox>
                                                <asp:TextBox ID="txtLugBienInmueble" runat="server" Enabled="False" CssClass="col-5"></asp:TextBox>
                                                <asp:Button ID="btnLugBienInmueble" runat="server" Text="..." OnClick="btnLugBienInmueble_Click" />
                                                <input id="hidCodLBI" type="hidden" />
                                                <input id="hidNomLBI" type="hidden" />
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator57"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Lugar Bien es requerido..."
                                                    ControlToValidate="txtCodLugBienInmueble"
                                                    ValidationGroup="inmueble"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender57"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator57_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator57" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label154" runat="server" Text="Calle Principal"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCallePrincipalBienInmueble" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator53"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Calle Principal es requerido..."
                                                    ControlToValidate="txtCallePrincipalBienInmueble"
                                                    ValidationGroup="inmueble"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender53"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator53_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator53" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label155" runat="server" Text="Calle Secudaria"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCalleSecundariaBienInmueble" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator55"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Calle Secundaria es requerido..."
                                                    ControlToValidate="txtCalleSecundariaBienInmueble"
                                                    ValidationGroup="inmueble"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender55"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator55_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator55" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label156" runat="server" Text="Sector"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtSectorBienInmueble" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator54"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Sector es requerido..."
                                                    ControlToValidate="txtSectorBienInmueble"
                                                    ValidationGroup="inmueble"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender54"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator54_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator54" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label157" runat="server" Text="Barrio"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtBarrioBienInmueble" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator56"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Barrio es requerido..."
                                                    ControlToValidate="txtBarrioBienInmueble"
                                                    ValidationGroup="inmueble"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtende561"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator56_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator56" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label158" runat="server" Text="# Casa"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtNumCasaBienInmueble" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label159" runat="server" Text="Hipotecado"></asp:Label>
                                                <br />
                                                <asp:CheckBox ID="chkHipotecaBienInmueble" runat="server" />
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label160" runat="server" Text="Prendado"></asp:Label>
                                                <br />
                                                <asp:CheckBox ID="chkPrendadoBienInmueble" runat="server" />
                                            </div>
                                            <div class="col-3">
                                                <asp:Label ID="Label161" runat="server" Text="Observaciones"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtObservacionesBienInmueble" runat="server" TextMode="MultiLine" CssClass="col-10"></asp:TextBox>
                                            </div>
                                            <div style="display: none">
                                                <asp:Label ID="lblBienesInmuebles" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblNumGridBienInm" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-1 caja">
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnNuevoBienInmueble" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoBienInmueble_Click" />
                                        </div>
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnAgregarBienInmueble" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarBienInmueble_Click" />
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div class="scroll-y tablaFija col-10" style="max-height: 200px;">
                                        <asp:GridView ID="grdBienesInmuebles" Width="100%" runat="server" EmptyDataText="No hay datos..." CssClass="table col-10" AutoGenerateColumns="False" OnRowCommand="grdBienesInmuebles_RowCommand">
                                            <Columns>

                                                <asp:TemplateField HeaderText="Bien">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipoBienGRDBENESINMUE" Text='<%# Eval("TIPO_BIEN") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec.Adqui.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaAdquisiGRDBENESINMUE" Text='<%# Convert.ToDateTime(Eval("FECHA_ADQUISICION")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fec.Regis.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaRegGRDBENESINMUE" Text='<%# Convert.ToDateTime(Eval("FECHA_REG_PROPIEDAD")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="# Pre.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumPredioGRDBENESINMUE" Text='<%# Eval("NUM_PREDIO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Val.Bien">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorBienGRDBENESINMUE" Text='<%# Eval("VALOR_DEL_BIEN") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Lugar">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLugarGRDBENESINMUE" Text='<%# Eval("LUGAR_BIEN") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Des.Lugar">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripLugarGRDBENESINMUE" Text='<%# Eval("DESCRIP_LUG_BIENES_INM") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="C.Prin.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCallePrinGRDBENESINMUE" Text='<%# Eval("CALLE_PRIN") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="C.Secu.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCalleSecunGRDBENESINMUE" Text='<%# Eval("CALLE_SECU") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="#Casa">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumCasaGRDBENESINMUE" Text='<%# Eval("NUMEROCASA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Sector">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSectorGRDBENESINMUE" Text='<%# Eval("SECTOR") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Barrio">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBarrioGRDBENESINMUE" Text='<%# Eval("BARRIO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="H">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHipotecaGRDBENESINMUE" Text='<%# Eval("HIPOTECADO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="P">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPrendadoGRDBENESINMUE" Text='<%# Eval("PRENDADO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDBENESINMUE" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                                    <ItemStyle ForeColor="Red" />
                                                </asp:ButtonField>
                                            </Columns>
                                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatBienesMuebles">BIENES MUEBLES</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-3 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label162" runat="server" Text="Tipo de Bien:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtTipoBienMueble" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator58"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Tipo Bien es requerido..."
                                                    ControlToValidate="txtTipoBienMueble"
                                                    ValidationGroup="mueble"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender58"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator58_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator58" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label163" runat="server" Text="Marca:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtMarcaBienMueble" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label164" runat="server" Text="Placa:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtPlacaBienMueble" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label165" runat="server" Text="Valor:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtValBienMueble" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label166" runat="server" Text="Año de Fabricación:" Font-Size="9px"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtAnoFabBienMueble" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label167" runat="server" Text="Prendado:"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:CheckBox ID="chkPrendado" runat="server" />
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <asp:Label ID="Label168" runat="server" Text="Observaciones:"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtObservacionesBienMueble" runat="server" TextMode="MultiLine" CssClass="col-10"></asp:TextBox>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                            <div class="col-5 caja">
                                                <asp:Button ID="btnNuevoBienMueble" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoBienMueble_Click" />
                                            </div>
                                            <div class="col-5 caja">
                                                <asp:Button ID="btnAgregarBienMueble" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarBienMueble_Click" />
                                                <asp:Label ID="lblBienesMuebles" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblNumGridBienMueb" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-7 caja">
                                        <div class="col-10 tablaFija scroll-y" style="height: 200px;">
                                            <asp:GridView ID="grdBienesMuebles" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay datos..." OnRowCommand="grdBienesMuebles_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Tipo Bien">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoBienGRDBIENMUEBLES" Text='<%# Eval("TIPO_BIEN") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Placa">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPlacaGRDBIENMUEBLES" Text='<%# Eval("NUMERO_PLACA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Año Fabricacion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAnioFabriGRDBIENMUEBLES" Text='<%# Eval("ANIO_FABRICACION") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Marca">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblMarcaGRDBIENMUEBLES" Text='<%# Eval("MARCA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorGRDBIENMUEBLES" Text='<%# Eval("VALOR_DEL_BIEN") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Prendado">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPrendadoGRDBIENMUEBLES" Text='<%# Eval("PRENDADO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblObservacionesGRDBIENMUEBLES" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                    <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                                        <ItemStyle ForeColor="Red" />
                                                    </asp:ButtonField>
                                                </Columns>
                                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatBienesEfec">BIENES EFECTIVO</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-9 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-1">
                                                <asp:Label ID="Label17" runat="server" CssClass="etiquetaLabel" Text="ID"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtIDEfectivo" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator64"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="ID es requerido..."
                                                    ControlToValidate="txtIDEfectivo"
                                                    ValidationGroup="efectivo"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender64"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator64_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator64" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-4">
                                                <asp:Label ID="Label169" runat="server" Text="Lugar Efectivo"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodLugarTieneEfectivo" runat="server" CssClass="col-3" Enabled="False"></asp:TextBox>
                                                <asp:TextBox ID="txtLugarTieneEfectivo" runat="server" CssClass="col-5" Enabled="False"></asp:TextBox>
                                                <asp:Button ID="btnLugTieneEfectivo" runat="server" Text="..." OnClick="btnLugTieneEfectivo_Click" />
                                                <input id="hidCodLBE" type="hidden" /><input id="hidNomLBE" type="hidden" />
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator60"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Lugar Efectivo es requerido..."
                                                    ControlToValidate="txtCodLugarTieneEfectivo"
                                                    ValidationGroup="efectivo"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender60"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator60_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator60" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label170" runat="server" Text="Institución"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtInstitucionFinancieraEfectivo" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator61"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Institucion Financiera es requerido..."
                                                    ControlToValidate="txtInstitucionFinancieraEfectivo"
                                                    ValidationGroup="efectivo"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender61"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator61_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator61" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label171" runat="server" Text="Tipo Efectivo"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTipoEfectivo" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator59"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Tipo Efectivo es requerido..."
                                                    ControlToValidate="txtTipoEfectivo"
                                                    ValidationGroup="efectivo"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender59"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator59_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator59" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label172" runat="server" Text="Tipo Cuenta"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlTipoCuenta" CssClass="col-9" runat="server">
                                                    <asp:ListItem>Corriente</asp:ListItem>
                                                    <asp:ListItem>Ahorros</asp:ListItem>
                                                    <asp:ListItem>Poliza</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Label ID="lblBienesEfectivo" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblNumGridEfectivo" runat="server" Visible="False"></asp:Label>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label173" runat="server" Text="Número de Cuenta"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtNumCuentaEfectivo" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator62"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Numero de Cuenta es requerido..."
                                                    ControlToValidate="txtNumCuentaEfectivo"
                                                    ValidationGroup="efectivo"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender62"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator62_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator62" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label174" runat="server" Text="Fecha de Inversión"></asp:Label>
                                                <br />
                                                <cc1:DatePicker ID="txtFechaInversionEfectivo" runat="server" CalendarDate="" TextCssClass="" />
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label175" runat="server" Text="Total Efectivo"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTotalEfectivo" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" TargetControlID="txtTotalEfectivo"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTotalEfectivo">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator63"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Total Efectivo es requerido..."
                                                    ControlToValidate="txtTotalEfectivo"
                                                    ValidationGroup="efectivo"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender63"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator63_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator63" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-4">
                                                <asp:Label ID="Label176" runat="server" Text="Observaciones"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtObservacionEfectivo" runat="server" TextMode="MultiLine" CssClass="col-10"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-1 caja">
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnNuevoBienEfectivo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoBienEfectivo_Click" />
                                        </div>

                                        <div class="col-10 caja">
                                            <asp:Button ID="btnAgregarBienEfectivo" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarBienEfectivo_Click" />
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <div class="col-10 scroll-y tablaFija" style="max-height: 200px;">
                                            <asp:GridView ID="grdBienesEfectivo" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay datos..." OnRowCommand="grdBienesEfectivo_RowCommand">
                                                <Columns>

                                                    <asp:TemplateField HeaderText="ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblIdGRDBIENESEFEC" Text='<%# Eval("ID") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Lugar Efectivo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblLugarEfectivoGRDBIENESEFEC" Text='<%# Eval("LUGAR_TIENE_EFEC") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Descrip.Lugar Efectivo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescLugarEfectivoGRDBIENESEFEC" Text='<%# Eval("DESCRIP_LUGAR") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Institucion Financiera">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInsFinancieraGRDBIENESEFEC" Text='<%# Eval("INST_FINANCIERA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tipo Efectivo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoEfectivoGRDBIENESEFEC" Text='<%# Eval("TIPO_EFECTIVO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tipo Cuenta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoCuentaGRDBIENESEFEC" Text='<%# Eval("TIPO_CUENTA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Numero de Cuenta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumCuentaGRDBIENESEFEC" Text='<%# Eval("NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Inversion">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaInvGRDBIENESEFEC" Text='<%# Convert.ToDateTime(Eval("FECHA_INVERSION")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Total Efectivo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTotEfectivoGRDBIENESEFEC" Text='<%# Eval("TOTAL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblObservacionesGRDBIENESEFEC" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                    <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                                        <ItemStyle ForeColor="Red" />
                                                    </asp:ButtonField>
                                                </Columns>
                                                <HeaderStyle CssClass="color-white table-header tableHeader bg-high-blue" />
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatPasivos">PASIVOS</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-4 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-2">
                                                <asp:Label ID="Label18" runat="server" CssClass="etiquetaLabel" Text="ID"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtIDPasivos" runat="server" CssClass="col-4"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator65"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="ID es requerido..."
                                                    ControlToValidate="txtIDPasivos"
                                                    ValidationGroup="pasivo"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender65"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator65_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator65" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label177" runat="server" Text="Tipo Pasivo"></asp:Label>
                                            </div>

                                            <div class="col-8">
                                                <asp:TextBox ID="txtTipoPasivo" runat="server" ToolTip="Deudas, alimentacion, pensiones, etc." CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator66"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Tipo Pasivo es requerido..."
                                                    ControlToValidate="txtTipoPasivo"
                                                    ValidationGroup="pasivo"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender66"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator66_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator66" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label178" runat="server" Text="Institución Financiera o Persona Acreedora"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtInstitucionFinancieraAcreedoraPasivos" runat="server" ToolTip="Nombre de la institucion financiera a la que debe el dinero" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator68"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Institucion Financiera o Persona Acreedora es requerido..."
                                                    ControlToValidate="txtInstitucionFinancieraAcreedoraPasivos"
                                                    ValidationGroup="pasivo"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender68"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator68_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator68" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label179" runat="server" Text="Lugar Deuda:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtCodLugPasivo" runat="server" Enabled="False" CssClass="col-3"></asp:TextBox>
                                                <asp:TextBox ID="txtLugPasivo" runat="server" Enabled="False" CssClass="col-5"></asp:TextBox>
                                                <asp:Button ID="btnLugarPasivo" runat="server" Text="..." OnClick="btnLugarPasivo_Click" />
                                                <input id="hidCodLPAS" type="hidden" /><input id="hidNomLPAS" type="hidden" />
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator67"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Lugar Deuda es requerido..."
                                                    ControlToValidate="txtCodLugPasivo"
                                                    ValidationGroup="pasivo"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender67"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator67_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator67" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label180" runat="server" Text="Total Pasivo:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtTotalPasivo" runat="server" CssClass="col-4"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" TargetControlID="txtTotalPasivo"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTotalPasivo">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator69"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Total Pasivo es requerido..."
                                                    ControlToValidate="txtTotalPasivo"
                                                    ValidationGroup="pasivo"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender69"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator69_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator69" Enabled="True">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label181" runat="server" Text="Observaciones:"></asp:Label>
                                            </div>
                                            <div class="col-8">
                                                <asp:TextBox ID="txtObservacionPasivos" runat="server" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                                <asp:Label ID="lblPasivos" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblNumGridPasivo" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                            <div class="col-5 caja">
                                                <asp:Button ID="btnNuevoPasivo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoPasivo_Click" />
                                            </div>
                                            <div class="col-5 caja">
                                                <asp:Button ID="btnAgregarPasivo" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarPasivo_Click" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-6 caja">
                                        <div style="max-height: 200px;" class="col-10 scroll-y tablaFija">
                                            <asp:GridView ID="grdPasivos" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay datos..." OnRowCommand="grdPasivos_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblIDGRDPASIVOS" runat="server" Text='<%# Bind("ID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Tipo Pasivo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoPasivoGRDPASIVOS" runat="server" Text='<%# Bind("TIPO_PASIVO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Lugar Deuda">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblLugarDeudaGRDPASIVOS" runat="server" Text='<%# Bind("LUGAR_TIENE_PASIVO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Desc.Lugar Deuda">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripLugarDeudaGRDPASIVOS" runat="server" Text='<%# Bind("DESC_LUGAR_PASIVO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Institucion Financiera o Persona Acreedora">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInsFinanGRDPASIVOS" runat="server" Text='<%# Bind("INST_MANT_PASIVO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Total Pasivo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTotalPasivoGRDPASIVOS" runat="server" Text='<%# Bind("TOTAL") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Observaciones">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblObservacionesGRDPASIVOS" runat="server" Text='<%# Bind("OBSERVACIONES") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                    <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                                        <ItemStyle ForeColor="Red" />
                                                    </asp:ButtonField>
                                                </Columns>
                                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatTarjetasCred">TARJETAS DE CREDITO</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-9 caja">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-1">
                                                <asp:Label ID="Label19" runat="server" Text="ID" CssClass="etiquetaLabel"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtIDTarCred" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator70"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="ID es requerido..."
                                                    ControlToValidate="txtIDTarCred"
                                                    ValidationGroup="tarcred"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender70"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator70_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator70">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label182" runat="server" Text="Institución Financiera"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtInstFinanTarjetasCredito" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator71"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Institucion Financiera es requerido..."
                                                    ControlToValidate="txtInstFinanTarjetasCredito"
                                                    ValidationGroup="tarcred"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender71"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator71_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator71">
                                                </asp:ValidatorCalloutExtender>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label183" runat="server" Text="Nombre Tarjeta"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtNombreTarjetasCredito" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-3">
                                                <asp:Label ID="Label184" runat="server" Text="Número de Tarjeta"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtNumTarjetasCredito" runat="server" CssClass="col-9"></asp:TextBox>
                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator72"
                                                    runat="server"
                                                    Text="*"
                                                    ForeColor="Red"
                                                    ErrorMessage="Numero de Tarjeta es requerido..."
                                                    ControlToValidate="txtNumTarjetasCredito"
                                                    ValidationGroup="tarcred"
                                                    SetFocusOnError="True"
                                                    Display="None" />
                                                <asp:ValidatorCalloutExtender
                                                    ID="ValidatorCalloutExtender72"
                                                    runat="server"
                                                    BehaviorID="RequiredFieldValidator72_ValidatorCalloutExtender"
                                                    TargetControlID="RequiredFieldValidator72">
                                                </asp:ValidatorCalloutExtender>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-2">
                                                <asp:Label ID="Label185" runat="server" Text="Fecha de Expedición"></asp:Label>
                                                <br />
                                                <cc1:DatePicker ID="txtFechaExpedicionTarjetasCredito" runat="server" CalendarDate="" TextCssClass="" />
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label186" runat="server" Text="Fecha de Vencimiento"></asp:Label>
                                                <br />
                                                <cc1:DatePicker ID="txtFechaVencimientoTarjetasCredito" runat="server" CalendarDate="" TextCssClass="" />
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label187" runat="server" Text="Cupo Otorgado"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCupoOtorgadoTarjetasCredito" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" TargetControlID="txtCupoOtorgadoTarjetasCredito"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCupoOtorgadoTarjetasCredito">
                                                </asp:FilteredTextBoxExtender>
                                            </div>

                                            <div class="col-4">
                                                <asp:Label ID="Label188" runat="server" Text="Observaciones"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtObservacionesTarjetasCredito" runat="server" TextMode="MultiLine" CssClass="col-10"></asp:TextBox>
                                                <asp:Label ID="lblTarCred" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblNumGridTarCred" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-1 caja">
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnNuevoTarjetaCredito" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoTarjetaCredito_Click" />
                                        </div>
                                        <div class="col-10 caja">
                                            <asp:Button ID="btnAgregarTarjetaCredito" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarTarjetaCredito_Click" />
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div class="col-10 scroll-y tablaFija" style="max-height: 200px;">
                                        <asp:GridView ID="grdTarjetasCredito" Width="100%" runat="server" CssClass="table col-10" AutoGenerateColumns="False" EmptyDataText="No hay datos..." OnRowCommand="grdTarjetasCredito_RowCommand">
                                            <Columns>

                                                <asp:TemplateField HeaderText="ID">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIdTarjetasCredGRDTARCRED" runat="server" Text='<%# Bind("ID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Institucion Emisora de la tarjeta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInsEmiTarjeGRDTARCRED" runat="server" Text='<%# Bind("INSTITUCION_FINAN") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nombre Tarjeta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNomTarjetaGRDTARCRED" runat="server" Text='<%# Bind("NOMBRE_TARJETA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Numero Tarjeta">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumTarjetaGRDTARCRED" runat="server" Text='<%# Bind("NUMERO_TARJETA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Expedicion">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaExpedicionGRDTARCRED" runat="server" Text='<%# Convert.ToDateTime(Eval("FECHA_EXPEDICION")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Vencimiento">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaVencimientoGRDTARCRED" runat="server" Text='<%# Convert.ToDateTime(Eval("FECHA_VENCIMIENTO")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cupo Otorgado">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCupoOtorgaGRDTARCRED" runat="server" Text='<%# Bind("CUPO_OTORGADO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDTARCRED" runat="server" Text='<%# Bind("OBSERVACIONES") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                <asp:ButtonField CommandName="eliminar" Text="eliminar">
                                                    <ItemStyle ForeColor="Red" />
                                                </asp:ButtonField>
                                            </Columns>
                                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatImg">IMAGENES</div>
                            <div class="acordeon-content">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <div class="col-10 flex flex-wrap">
                                            <div class="col-4 caja">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label189" runat="server" Text="Código Empleado:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:Label ID="lblCodigoEmpleado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label20" runat="server" Text="Num. Imagen: "></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:Label ID="lblNumImagenEmpl" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label2" runat="server" Text="Seleccionar Imagen: "></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:FileUpload ID="FileUpload1" runat="server" onchange="previewFile(this)" CssClass="col-10" />
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label4" runat="server" Text="Descripcion: "></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtDescripcionImgEmp" runat="server" Height="50px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                                    <div class="col-2 caja">
                                                        <asp:Button ID="btnGuardarImg" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarImg_Click" />
                                                        <asp:Label ID="lblSolicitud" runat="server" Style="display: none"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-4 caja">
                                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                    <asp:Label ID="Label13" runat="server" Text="Lista de Imagenes" Font-Bold="True" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                                                </div>
                                                <div class="col-10" style="margin-top: 5px">
                                                    <div class="col-10 scroll-y tablaFija" style="max-height: 200px;">
                                                        <asp:GridView ID="grdImgEmp" Width="100%" class="col-10 table" runat="server" CssClass="mGrid" AutoGenerateColumns="False" OnRowCommand="grdImgEmp_RowCommand">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Cod.Emp">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCodigoEmpGRDIMAGENES" Text='<%# Eval("codigo_empleado") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Descripción">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDescripcionGRDIMAGENES" Text='<%# Eval("descripcion") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="# Img.">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblNumImgGRDIMAGENES" Text='<%# Eval("num_id_imagen") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                                    <ItemStyle ForeColor="#000066" />
                                                                </asp:ButtonField>

                                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                                    <ItemStyle ForeColor="Red" />
                                                                </asp:ButtonField>
                                                            </Columns>
                                                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Image ID="ImgFoto" runat="server" Width="200px" Height="250px" />
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnGuardarImg" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatFormaPag">FORMA PAGO RUBROS</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-4">
                                        <asp:Label ID="Label34" runat="server" Text="Rubro"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtCodRubro" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:TextBox ID="txtDescripcionRubro" runat="server" CssClass="col-7" Enabled="False"></asp:TextBox>
                                        <asp:Button ID="btnBuscaRubDTS" runat="server" Text="..." OnClick="btnBuscaRubDTS_Click" />
                                        <input id="hidCodRDT" type="hidden" />
                                        <input id="hidNomRDT" type="hidden" />
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label31" runat="server" Text="Tipo de Pago"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="ddlTipoPagoFPR" runat="server" CssClass="col-9">
                                            <asp:ListItem Value="A">Acumulado</asp:ListItem>
                                            <asp:ListItem Value="M">Mensual</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label32" runat="server" Text="Formula"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtFormulaFP" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>

                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGurdarFPRub" runat="server" Text="Guardar" OnClick="btnGurdarFPRub_Click" CssClass="col-10" />
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="Panel18" runat="server" Height="300px" ScrollBars="Vertical">
                                        <asp:GridView ID="grdRubrosFormaPago" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table col-10" OnRowCommand="grdRubrosFormaPago_RowCommand" EmptyDataText="No existe registro de rubros asignados al empleado..">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Rub.Código">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRubroCodigoGRDFORPAG" Text='<%# Eval("rub_codigo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Rub.Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRubroDescripcionGRDFORPAG" Text='<%# Eval("rub_descripcion") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tipo Pago">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipoPAgoGRDFORPAG" Text='<%# Eval("rub_tipo_pago") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Formula">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRubroFormulaGRDFORPAG" Text='<%# Eval("rub_formula") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="editar" Text="Editar">
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>

                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                    <ItemStyle ForeColor="Red" />
                                                </asp:ButtonField>

                                            </Columns>
                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <div style="display: none">
                                    <asp:Label ID="lblSolicitudFP" runat="server" Visible="False"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatVinculados">INFORMACIÓN VINCULADOS</div>
                            <div class="acordeon-content">
                                <div class="col-10">
                                    <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="200px">
                                        <asp:GridView ID="grdVinculados" Width="100%" class="col-10 table" runat="server" CssClass="table" AutoGenerateColumns="False" OnRowCommand="grdImgEmp_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Indentificación">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIDVinculadoGRDVIN" Text='<%# Eval("IDENTIFICACION_VINCULADO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nombre">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombresVinculadosGRDVIN" Text='<%# Eval("NOMBRES_VINCULADO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item" id="divMoviPersonales">
                            <div class="acordeon-header txt-align-center" id="DatMovimientoPersonal">MOVIMIENTOS DEL PERSONAL</div>
                            <div class="acordeon-content" style="position: relative;">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-5 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label198" runat="server" Text="Cargo Actual" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>
                                        <asp:Panel ID="pnl3" CssClass="col-10" runat="server">
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label200" runat="server" Text="Cargo:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlCargoActual" CssClass="col-9" runat="server" Enabled="false" OnSelectedIndexChanged="ddlCargoActual_SelectedIndexChanged1" AutoPostBack="true"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label226" runat="server" Text="Es cargo vinculado:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:CheckBox ID="chkMoviPersonalCargoVinculadoActual" CssClass="col-2 txt-align-left" runat="server" Enabled="false" OnSelectedIndexChanged="ddlCargoActual_SelectedIndexChanged"></asp:CheckBox>
                                                </div>
                                            </div> 
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label201" runat="server" Text="Fecha Inicio:"></asp:Label>
                                                </div>
                                                <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                    <asp:TextBox ID="txtFechaIniCA" runat="server" CssClass="col-6" Font-Bold="False"  Enabled="false"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender5" runat="server" TargetControlID="txtFechaIniCA" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImgCA" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                    <asp:CalendarExtender ID="txtFechaIniCA_CalendarExtender3" PopupButtonID="ImgCA" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIniCA" />
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label202" runat="server" Text="Fecha Fin:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtFechaFinCA" runat="server" CssClass="col-6" Font-Bold="False" Enabled="false"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender6" runat="server" TargetControlID="txtFechaFinCA" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImgCI" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                    <asp:CalendarExtender ID="CalendarExtender4" PopupButtonID="ImgCI" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinCA" />
                                                </div>
                                            </div> 

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">   
                                                <div class="col-2">
                                                    <asp:Label ID="Label233" runat="server" Text="Sucursal Cargo:"></asp:Label>
                                                </div>
                                                <div class="col-5">   
                                                   <asp:TextBox ID="txtSucursalCargo" runat="server" CssClass="col-6" Font-Bold="False"  Enabled="false"></asp:TextBox>
                                                </div>
                                            </div> 

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">  
                                                <div class="col-2">
                                                    <asp:Label ID="Label234" runat="server" Text="Grupo de Trabajo:"></asp:Label>
                                                </div>
                                                <div class="col-5">   
                                                   <asp:TextBox ID="txtGrupoDeTrabajo" runat="server" CssClass="col-6" Font-Bold="False"  Enabled="false"></asp:TextBox>
                                                </div>
                                            </div> 


                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">  
                                                <div class="col-2">
                                                    <asp:Label ID="Label235" runat="server" Text="NivelJerarquico:"></asp:Label>
                                                </div>
                                                <div class="col-5">   
                                                   <asp:TextBox ID="txtNivelJerarquico" runat="server" CssClass="col-6" Font-Bold="False"  Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:CheckBox ID="chkModificaInfoCA" CssClass="txt-small" AutoPostBack="true" OnCheckedChanged="chkModificaInfoCA_CheckedChanged" runat="server" Text="Agregar"/>
                                        </div>
                                        <asp:Panel ID="pnlMoviCarga" CssClass="col-10" runat="server">


                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                <asp:Label ID="Label199" runat="server" Text="Cargo Nuevo" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label203" runat="server" Text="Cargo:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlCargoNuevo" CssClass="col-9" AutoPostBack="True" runat="server" OnSelectedIndexChanged="ddlCargoNuevo_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label227" runat="server" Text="Es cargo vinculado:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:CheckBox ID="chkMoviPersonalCargoVinculadoNuevo" CssClass="col-2 txt-align-left" runat="server" Enabled="false"></asp:CheckBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label204" runat="server" Text="Fecha Inicio:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtFechaIniCargoNuevo" runat="server" CssClass="col-6" Font-Bold="False" Enabled="true"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender7" runat="server" TargetControlID="txtFechaIniCargoNuevo" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImgCNI" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                    <asp:CalendarExtender ID="CalendarExtender5" PopupButtonID="ImgCNI" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIniCargoNuevo" />
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label205" runat="server" Text="Fecha Fin:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtFechaFinCargoNuevo" runat="server" CssClass="col-6"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender8" runat="server" TargetControlID="txtFechaFinCargoNuevo" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImgCNF" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                    <asp:CalendarExtender ID="CalendarExtender6" PopupButtonID="ImgCNF" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinCargoNuevo" />
                                                </div>
                                            </div> 
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">  
                                                 <div class="col-2">
                                                    <asp:Label ID="Label230" runat="server" Text="Sucursales: "></asp:Label>
                                                </div> 
                                                <div class="col-2">
                                                      <asp:DropDownList ID="ddlSucursales" CssClass="col-9" AutoPostBack="True" runat="server" Enabled="false"></asp:DropDownList>
                                                </div>
                                            </div> 

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label231" runat="server" Text="Grupo de Trabajo: "></asp:Label>
                                                </div>
                                                <div class="col-2">
                                                    <asp:DropDownList ID="ddlGrupoDeTrabajo" CssClass="col-9" AutoPostBack="True" runat="server">
                                                        <asp:ListItem Value="1" Selected="True">JEFE</asp:ListItem>
                                                        <asp:ListItem Value="2">INVERSIONES</asp:ListItem>
                                                        <asp:ListItem Value="3">CREDITO</asp:ListItem>
                                                        <asp:ListItem Value="4">OPERATIVO</asp:ListItem>
                                                        <asp:ListItem Value="5">CAJERO</asp:ListItem>
                                                        <asp:ListItem Value="6">JEFE DE VENTANILLA</asp:ListItem>
                                                        <asp:ListItem Value="7">NATIVO FINTECH</asp:ListItem>
                                                        <asp:ListItem Value="8">ANALÍTICA Y DATOS </asp:ListItem>
                                                        <asp:ListItem Value="9">ASESORÍA JURÍDICA</asp:ListItem>
                                                        <asp:ListItem Value="10">AUDITORIA INTERNA</asp:ListItem>
                                                        <asp:ListItem Value="11">COBRANZAS</asp:ListItem>
                                                        <asp:ListItem Value="12">CONSEJO DE ADMINSITRACIÓN</asp:ListItem>
                                                        <asp:ListItem Value="13">CONTACT CENTER</asp:ListItem>
                                                        <asp:ListItem Value="14">CUMPLIMIENTO</asp:ListItem>
                                                        <asp:ListItem Value="15">FINANCIERO</asp:ListItem>
                                                        <asp:ListItem Value="16">GERENCIA</asp:ListItem>
                                                        <asp:ListItem Value="17">LOGISTICA</asp:ListItem>
                                                        <asp:ListItem Value="18">MARKETING</asp:ListItem>
                                                        <asp:ListItem Value="19">NEGOCIOS</asp:ListItem>
                                                        <asp:ListItem Value="20">PLANIFICACION</asp:ListItem>
                                                        <asp:ListItem Value="21">RIESGOS INTEGRALES</asp:ListItem>
                                                        <asp:ListItem Value="22">SEGURIDAD INTEGRAL</asp:ListItem>
                                                        <asp:ListItem Value="23">SERVICIOS ELECTRÓNICOS</asp:ListItem>
                                                        <asp:ListItem Value="24">SERVICIOS GENERALES</asp:ListItem>
                                                        <asp:ListItem Value="25">TALENTO HUMANO</asp:ListItem>
                                                        <asp:ListItem Value="26">TICS</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div> 

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label232" runat="server" Text="Nivel Jerarquico: "></asp:Label>
                                                </div>
                                                <div class="col-2">
                                                    <asp:DropDownList ID="ddlNivelJerarquico" CssClass="col-9" AutoPostBack="True" runat="server">
                                                        <asp:ListItem Value="1" Selected="True">ESTRATÉGICO</asp:ListItem>
                                                        <asp:ListItem Value="2">OPERATIVO</asp:ListItem>
                                                        <asp:ListItem Value="3">TÁCTICO</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>


                                        </asp:Panel>
                                        <div class="col-3">
                                            <asp:LinkButton ID="lnkHistorialCargos" runat="server" OnClick="lnkVerHistorialCargos_Click">Ver Historial</asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-5 caja">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                            <asp:Label ID="Label206" runat="server" Text="Encargos de trabajo" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:CheckBox ID="chkModificaInfoEncargos" CssClass="txt-small" AutoPostBack="true" OnCheckedChanged="chkModificaInfoEncargos_CheckedChanged" runat="server" Text="Agregar" />
                                            <asp:CheckBox ID="checkActualizaFechaEncargo" CssClass="txt-small" AutoPostBack="true" OnCheckedChanged="checkActualizaFechaEncargo_CheckedChanged" runat="server" Text="Modificar" Enabled="false" />
                                        </div>

                                        <asp:Panel ID="pnlEncargos" CssClass="col-10" runat="server" >
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label207" runat="server" Text="Fecha Encargo:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label208" runat="server" Text="Fecha Incio"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtFechaIniEncargo" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender9" runat="server" TargetControlID="txtFechaIniEncargo" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImgFIEN" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                    <asp:CalendarExtender ID="txtFechaIniEncargo_CalendarExtender3" PopupButtonID="ImgFIEN" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIniEncargo" />
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label209" runat="server" Text="Fecha Fin"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtFechaFinEncargo" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender10" runat="server" TargetControlID="txtFechaFinEncargo" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImgFIENF" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                    <asp:CalendarExtender ID="txtFechaFinEncargo_CalendarExtender3" PopupButtonID="ImgFIENF" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinEncargo" />
                                                    <br />
                                                </div>
                                            </div>
                                             <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">  
                                                 <div class="col-2">
                                                    <asp:Label ID="Label236" runat="server" Text="Sucursales: "></asp:Label>
                                                </div> 
                                                <div class="col-2">
                                                      <asp:DropDownList ID="ddlSucursalesEncargo" CssClass="col-9" AutoPostBack="True" runat="server"></asp:DropDownList>
                                                </div>
                                            </div> 

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label210" runat="server" Text="Cargo que va a encargar:"></asp:Label>
                                                </div>
                                                <div class="col-1">
                                                    <asp:TextBox ID="TextCodigoCargoMovimiento" runat="server" CssClass="col-9" ToolTip="Numerico"></asp:TextBox>

                                                </div>
                                                <div class="col-7">
                                                    <asp:DropDownList ID="ddlCargoEncargos" AutoPostBack="true" OnSelectedIndexChanged="ddlCargoEncargos_SelectedIndexChanged" CssClass="col-9" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label246" runat="server" Text="Es cargo vinculado:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:CheckBox ID="chkEncargoVinculado" Enabled="false" runat="server" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label211" runat="server" Text="Persona a la reemplaza:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoPersonaReemplaza" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                                    <asp:TextBox ID="txtNombrePersonaReemplaza" Enabled="false" CssClass="col-7" runat="server"></asp:TextBox>
                                                    <asp:Button ID="btnBuscaPersonaReemplaza" runat="server" Text="..." OnClick="btnBuscaPersonaReemplaza_Click" Visible="false" />
                                                    <input id="HiddenPR" type="hidden" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label224" runat="server" Text="Buscar:"></asp:Label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>

                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnBuscarEmpReemplaza" runat="server" Text="Buscar" OnClick="btnBuscarEmpReemplaza_Click" CssClass="col-10" />
                                                </div>
                                            </div>

                                            <div class="col-10">
                                                <asp:Panel ID="pnlBuscaEmpleados" runat="server" CssClass="tablaFija col-10" Height="300px" ScrollBars="Vertical">
                                                    <asp:GridView ID="grdEmpleados" Width="100%" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                                        AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdEmpleados_RowCommand">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Apellido Paterno">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblApellidoPaternoGRDEMP" Text='<%# Eval("MCLI_APELLIDO_PAT") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Apellido Materno">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblApellidoMaternoGRDEMP" Text='<%# Eval("MCLI_APELLIDO_MAT") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Nombres">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNombresGRDEMP" Text='<%# Eval("MCLI_NOMBRES") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Num. Identificacion">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNumeroIdentificacionGRDEMP" Text='<%# Eval("NUMERO_IDENTIFICACION") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Código Empleado">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoEmpleadoGRDEMP" Text='<%# Eval("CODIGO_EMPLEADO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </div>
                                        </asp:Panel>
                                        <div class="col-3">
                                            <asp:LinkButton ID="lnkHistorialEncargos" runat="server" OnClick="lnkVerHistorialEncargos_Click">Ver Historial</asp:LinkButton>
                                        </div> 


                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                            <asp:Label ID="Label238" runat="server" Text="Cambio lugar de trabajo" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>
                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:CheckBox ID="chckCambioLugarDeTrabajo" CssClass="txt-small" AutoPostBack="true" runat="server" Text="Agregar" OnCheckedChanged="chckCambioLugarDeTrabajo_CheckedChanged" />
                                        </div>

                                        <asp:Panel ID="pnlCambioLugarTrabajo" CssClass="col-10" runat="server" Enabled="false">


                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label239" runat="server" Text="Cargo:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlCargoCambioLugarDeTrabajo" CssClass="col-9" AutoPostBack="True" runat="server" Enabled="false"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label240" runat="server" Text="Es cargo vinculado:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:CheckBox ID="chckEsVinculadoCambioLugarTrabajo" CssClass="col-2 txt-align-left" runat="server" Enabled="false"></asp:CheckBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label241" runat="server" Text="Fecha Inicio:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtFechaInicioCambioLugarDeTrabajo" runat="server" CssClass="col-6" Font-Bold="False" Enabled="true"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender14" runat="server" TargetControlID="txtFechaInicioCambioLugarDeTrabajo" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImgCLTI" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                    <asp:CalendarExtender ID="CalendarExtender7" PopupButtonID="ImgCLTI" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaInicioCambioLugarDeTrabajo" />
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label ID="Label242" runat="server" Text="Fecha Fin:"></asp:Label>
                                                </div>
                                                <div class="col-3">
                                                    <asp:TextBox ID="txtFechaFinCambioLugarDeTrabajo" runat="server" CssClass="col-6"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender15" runat="server" TargetControlID="txtFechaFinCambioLugarDeTrabajo" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImgCLTF" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                    <asp:CalendarExtender ID="CalendarExtender8" PopupButtonID="ImgCLTF" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinCambioLugarDeTrabajo" />
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label243" runat="server" Text="Sucursales: "></asp:Label>
                                                </div>
                                                <div class="col-2">
                                                    <asp:DropDownList ID="ddlSucursalesCambioLugarDeTrabajo" CssClass="col-9" AutoPostBack="True" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label244" runat="server" Text="Grupo de Trabajo: "></asp:Label>
                                                </div>
                                                <div class="col-2">
                                                    <asp:DropDownList ID="ddlGrupoTrabajoCambioLugarTrabajo" CssClass="col-9" AutoPostBack="True" runat="server">
                                                        <asp:ListItem Value="1" Selected="True">JEFE</asp:ListItem>
                                                        <asp:ListItem Value="2">INVERSIONES</asp:ListItem>
                                                        <asp:ListItem Value="3">CREDITO</asp:ListItem>
                                                        <asp:ListItem Value="4">OPERATIVO</asp:ListItem>
                                                        <asp:ListItem Value="5">CAJERO</asp:ListItem>
                                                        <asp:ListItem Value="6">JEFE DE VENTANILLA</asp:ListItem>
                                                        <asp:ListItem Value="7">NATIVO FINTECH</asp:ListItem>
                                                        <asp:ListItem Value="8">ANALÍTICA Y DATOS </asp:ListItem>
                                                        <asp:ListItem Value="9">ASESORÍA JURÍDICA</asp:ListItem>
                                                        <asp:ListItem Value="10">AUDITORIA INTERNA</asp:ListItem>
                                                        <asp:ListItem Value="11">COBRANZAS</asp:ListItem>
                                                        <asp:ListItem Value="12">CONSEJO DE ADMINSITRACIÓN</asp:ListItem>
                                                        <asp:ListItem Value="13">CONTACT CENTER</asp:ListItem>
                                                        <asp:ListItem Value="14">CUMPLIMIENTO</asp:ListItem>
                                                        <asp:ListItem Value="15">FINANCIERO</asp:ListItem>
                                                        <asp:ListItem Value="16">GERENCIA</asp:ListItem>
                                                        <asp:ListItem Value="17">LOGISTICA</asp:ListItem>
                                                        <asp:ListItem Value="18">MARKETING</asp:ListItem>
                                                        <asp:ListItem Value="19">NEGOCIOS</asp:ListItem>
                                                        <asp:ListItem Value="20">PLANIFICACION</asp:ListItem>
                                                        <asp:ListItem Value="21">RIESGOS INTEGRALES</asp:ListItem>
                                                        <asp:ListItem Value="22">SEGURIDAD INTEGRAL</asp:ListItem>
                                                        <asp:ListItem Value="23">SERVICIOS ELECTRÓNICOS</asp:ListItem>
                                                        <asp:ListItem Value="24">SERVICIOS GENERALES</asp:ListItem>
                                                        <asp:ListItem Value="25">TALENTO HUMANO</asp:ListItem>
                                                        <asp:ListItem Value="26">TICS</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label245" runat="server" Text="Nivel Jerarquico: "></asp:Label>
                                                </div>
                                                <div class="col-2">
                                                    <asp:DropDownList ID="ddlNivelJerarquicoCambioLugarTrabajo" CssClass="col-9" AutoPostBack="True" runat="server">
                                                        <asp:ListItem Value="1" Selected="True">ESTRATÉGICO</asp:ListItem>
                                                        <asp:ListItem Value="2">OPERATIVO</asp:ListItem>
                                                        <asp:ListItem Value="3">TÁCTICO</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                        </asp:Panel>

                                    </div> 
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatEvaluaciones">EVALUACIONES</div>
                            <div class="acordeon-content" style="position: relative;">
                                <div class="col-10">
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-5 caja">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                <asp:Label ID="Label212" runat="server" Text="Clima laboral" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10" style="margin-top:5px">
                                                <asp:CheckBox ID="chkModificaClimaLaboral" Text="Agregar" AutoPostBack="true" OnCheckedChanged="chkModificaClimaLaboral_CheckedChanged" runat="server" CssClass="txt-small" />
                                            </div>

                                            <asp:Panel ID="pnlClimaLaboral" CssClass="col-10" runat="server">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label214" runat="server" Text="Fecha de Aplicación:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtFechaAplicaCliLab" runat="server" CssClass="col-3" Font-Bold="False"></asp:TextBox>
                                                        <asp:MaskedEditExtender
                                                            ID="MaskedEditExtender11" runat="server" TargetControlID="txtFechaAplicaCliLab" Mask="99/99/9999" MessageValidatorTip="true"
                                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                        <asp:ImageButton ID="ImgFCLILAB" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                        <asp:CalendarExtender ID="CalendarExtender3" PopupButtonID="ImgFCLILAB" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaAplicaCliLab" />
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label215" runat="server" Text="Nota obtenida por persona y por proceso:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtNotaObtPersonaProc" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label216" runat="server" Text="Sucursal:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:DropDownList ID="ddlSucursalEvaluaciones" CssClass="col-6" runat="server"></asp:DropDownList>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                            <div class="col-3">
                                                <asp:LinkButton ID="lnkHistorialClimaLaboral" runat="server" OnClick="lnkVerHistorialClimaLaboral_Click">Ver Historial</asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-5 caja">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                                <asp:Label ID="Label213" runat="server" Text="Desempeño" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10">
                                                <asp:CheckBox ID="chkModificaDesempeno" Text="Agregar" AutoPostBack="true" OnCheckedChanged="chkModificaDesempeno_CheckedChanged" runat="server" CssClass="txt-small" />
                                            </div>

                                            <asp:Panel ID="pnlDesempeno" runat="server">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label217" runat="server" Text="Fecha de Aplicación:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtFechaAplicaDesem" runat="server" CssClass="col-3" Font-Bold="False"></asp:TextBox>
                                                        <asp:MaskedEditExtender
                                                            ID="MaskedEditExtender12" runat="server" TargetControlID="txtFechaAplicaDesem" Mask="99/99/9999" MessageValidatorTip="true"
                                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                        <asp:ImageButton ID="ImgFADES" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                        <asp:CalendarExtender ID="txtFechaAplicaDesem_CalendarExtender7" PopupButtonID="ImgFADES" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaAplicaDesem" />
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label218" runat="server" Text="Nota obtenida por evaluador por persona y por proceso:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtNotaObtEvaluaciones" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label219" runat="server" Text="Sucursal:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:DropDownList ID="ddlSucursalesDesem" CssClass="col-6" runat="server"></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label220" runat="server" Text="Nota obtenida general:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtNotaGeneral" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                            <div class="col-3">
                                                <asp:LinkButton ID="lnkVerHistorialDesempeno" runat="server" OnClick="lnkVerHistorialDesempeno_Click">Ver Historial</asp:LinkButton>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatVacaciones">VACACIONES</div>
                            <div class="acordeon-content">
                                <div class="col-10 flex flex-wrap">
                                 <div class="col-10 caja">
                                     <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                         <div class="col-2">
                                             <asp:Label ID="Label255" runat="server" Text="Número de días gozados: "></asp:Label>
                                         </div>
                                         <div class="col-7">
                                             <asp:TextBox ID="txtNumDiasGozados" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                         </div>
                                     </div>

                                     <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                         <div class="col-2">
                                             <asp:Label ID="lblDiasDisponibles" Text='Numero de dias disponibles: ' runat="server"></asp:Label>
                                         </div>
                                         <div class="col-7">
                                             <asp:TextBox ID="txtDiasDisponibles" ReadOnly="true" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                         </div>
                                     </div>

                                     <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                         <div class="col-2">
                                             <asp:Label ID="Label256" runat="server" Text="Número de horas disponibles: "></asp:Label>
                                         </div>
                                         <div class="col-7">
                                             <asp:TextBox ID="txtNumHorasDisponibles" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                         </div>
                                     </div>

                                     <div class="col-10" style="margin-top:5px">
                                        <asp:Panel ID="pnlVacaciones" runat="server" ScrollBars="Vertical" Height="200px">
                                            <asp:GridView ID="grdVacaciones" Width="100%" class="col-10 table" runat="server" 
                                                CssClass="table" AutoGenerateColumns="False" EmptyDataText="No hay datos." >
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Desde">
                                                        <ItemTemplate>
                                                            <asp:Label Text='<%# Eval("fecha_inicial") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Hasta">
                                                        <ItemTemplate>
                                                            <asp:Label  Text='<%# Eval("fecha_final") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Numero de dias">
                                                        <ItemTemplate>
                                                            <asp:Label Text='<%# Eval("dias_solicita") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>

                                        </div>
                                    </div>
                            </div>
                        </div>

                        <div class="acordeon-item">
                            <div class="acordeon-header txt-align-center" id="DatAmonestaciones">AMONESTACIONES</div>
                            <div class="acordeon-content" style="position: relative;">
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-5 caja">
                                        <div class="col-10">
                                            <asp:CheckBox ID="chkModificaAmonestaciones" Text="Agregar" CssClass="txt-small" OnCheckedChanged="chkModificaAmonestaciones_CheckedChanged" AutoPostBack="true" runat="server" />
                                        </div>

                                        <asp:Panel ID="pnlAmonestaciones" runat="server">
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label221" runat="server" Text="Fecha:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFechaAmonestacion" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender13" runat="server" TargetControlID="txtFechaAmonestacion" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImgFAMONESTACION" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                                                    <asp:CalendarExtender ID="txtFechaAmonestacion_CalendarExtender7" PopupButtonID="ImgFAMONESTACION" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaAmonestacion" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label222" runat="server" Text="Tipo:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlTipoAmonestacion" CssClass="col-6" runat="server" OnSelectedIndexChanged="ddlTipoAmonestacion_SelectedIndexChanged" AutoPostBack="true">
                                                        <asp:ListItem Selected="True" Value="0">--Seleccionar--</asp:ListItem>
                                                        <asp:ListItem Value="1">Verbal</asp:ListItem>
                                                        <asp:ListItem Value="2">Escrita</asp:ListItem>
                                                        <asp:ListItem Value="3">Pecuniaria</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label223" runat="server" Text="Motivo:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtMotivoAmonestacion" CssClass="col-6" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                </div>
                                            </div> 
                                        </asp:Panel> 
                                        <asp:Panel runat="server" Id="PnlAmonestacion" Visible="false">
                                                 <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="lblPorcentajeAmonestatacion" runat="server" Text="% Amonestacion:"></asp:Label>
                                                </div>
                                                <div class="col-4">
                                                    <asp:DropDownList ID="ddlPorcentajeAmonesatcion" CssClass="col-6" runat="server">
                                                        <asp:ListItem Selected="True" Value="0">--Seleccionar--</asp:ListItem>
                                                        <asp:ListItem Value="1">1</asp:ListItem>
                                                        <asp:ListItem Value="2">2</asp:ListItem>
                                                        <asp:ListItem Value="3">3</asp:ListItem>
                                                        <asp:ListItem Value="4">4</asp:ListItem> 
                                                        <asp:ListItem Value="5">5</asp:ListItem>
                                                        <asp:ListItem Value="6">6</asp:ListItem> 
                                                        <asp:ListItem Value="7">7</asp:ListItem>
                                                        <asp:ListItem Value="8">8</asp:ListItem> 
                                                        <asp:ListItem Value="9">9</asp:ListItem>
                                                        <asp:ListItem Value="10">10</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </asp:Panel>
                                    </div>
                                    <div class="col-5 caja">
                                        <asp:Panel ID="Panel3" runat="server" ScrollBars="Vertical" Height="200px">
                                            <asp:GridView ID="grdHistorialAmonestacion" AutoGenerateColumns="false" CssClass="table"
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                                EmptyDataText="No existen registro..." runat="server">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Fecha">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_amonestacion") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tipo">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"Desc_amonestacion") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Motivo">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"motivo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="P.Amenostacion">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"porcentaje_amonestacion") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />

            <asp:Panel ID="pnlHistorial" runat="server" CssClass="modal">
                <div id="Div5" runat="server" class="modal-container" style="min-width: 500px;">
                    <div class="modal-header">
                        <h2>HISTORIAL</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>

                    <div class="modal-content">
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="200px">
                            <asp:GridView ID="grdHistorial" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                EmptyDataText="No existen registro..." runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Fecha Ingreso">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaIngresoGRDHISTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_ingreso") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Salida">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaSalidaGRDHISTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_salida") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Motivo Salida">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMotivoSalidaGRDHISTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"motivo_salida") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton10" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender12"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkHisto"
                PopupControlID="pnlHistorial"
                TargetControlID="LinkButton10" OnCancelScript="CancelarLN();">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlHistorialCargos" runat="server" CssClass="modal">
                <div id="Div1" runat="server" class="modal-container" style="min-width: 500px;">
                    <div class="modal-header">
                        <h2>HISTORIAL CARGOS</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>

                    <div class="modal-content">
                        <asp:Panel ID="Panel4" runat="server" ScrollBars="Vertical" Height="200px">
                            <asp:GridView ID="grdHistorialCargos" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                EmptyDataText="No existen registro..." runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cargo Anterior">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_CARGO_ACTUAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Inicio Anterior">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_ini_cargo_actual") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Fin Anterior">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_FIN_CARGO_ACTUAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cargo Nuevo">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_cargo_nuevo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Inicio">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_ini_cargo_nuevo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Fin">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_fin_cargo_nuevo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </asp:Panel>
            <asp:LinkButton ID="LinkButton2" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkHisto"
                PopupControlID="pnlHistorialCargos"
                TargetControlID="LinkButton2" OnCancelScript="CancelarLN();">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlHistorialEncargos" runat="server" CssClass="modal">
                <div id="Div2" runat="server" class="modal-container" style="min-width: 500px;">
                    <div class="modal-header">
                        <h2>HISTORIAL ENCARGOS</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>

                    <div class="modal-content">
                        <asp:Panel ID="Panel5" runat="server" ScrollBars="Vertical" Height="200px">
                            <asp:GridView ID="grdHistorialEncargos" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                EmptyDataText="No existen registro..." runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cargo">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_cargo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Reemplaza a">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombres_empl_reemplaza") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Inicio">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_ini_encargo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Fin">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_fin_encargo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </asp:Panel>
            <asp:LinkButton ID="LinkButton3" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkHisto"
                PopupControlID="pnlHistorialEncargos"
                TargetControlID="LinkButton3" OnCancelScript="CancelarLN();">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlHistorialClimaLaboral" runat="server" CssClass="modal">
                <div id="Div3" runat="server" class="modal-container" style="min-width: 500px;">
                    <div class="modal-header">
                        <h2>HISTORIAL Clima Laboral</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>

                    <div class="modal-content">
                        <asp:Panel ID="Panel6" runat="server" ScrollBars="Vertical" Height="200px">
                            <asp:GridView ID="grdHistorialClimaLaboral" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                EmptyDataText="No existen registro..." runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_aplicacion") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nota">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nota_obtenida") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Motivo Salida">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMotivoSalidaGRDHISTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_sucursal") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </asp:Panel>
            <asp:LinkButton ID="LinkButton5" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkHisto"
                PopupControlID="pnlHistorialClimaLaboral"
                TargetControlID="LinkButton5" OnCancelScript="CancelarLN();">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlHistorialDesempeno" runat="server" CssClass="modal">
                <div id="Div4" runat="server" class="modal-container" style="min-width: 500px;">
                    <div class="modal-header">
                        <h2>HISTORIAL Desempeño</h2>
                        <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                    </div>

                    <div class="modal-content">
                        <asp:Panel ID="Panel7" runat="server" ScrollBars="Vertical" Height="200px">
                            <asp:GridView ID="grdHistorialDesempeno" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                EmptyDataText="No existen registro..." runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Fecha de aplicacion">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaIngresoGRDHISTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_aplicacion") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nota obtenida por evaluador">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaSalidaGRDHISTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nota_obtenida_evaluador") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nota general">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMotivoSalidaGRDHISTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nota_obtenida_general") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sucursal">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMotivoSalidaGRDHISTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_sucursal") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </asp:Panel>
            <asp:LinkButton ID="LinkButton6" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender7"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkHisto"
                PopupControlID="pnlHistorialDesempeno"
                TargetControlID="LinkButton6" OnCancelScript="CancelarLN();">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkHisto" value="Done" type="button" />
            </div>

            <asp:Button ID="Buttoni" runat="server" Text="Button" Style="display: none" />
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
                <iframe id="Iframe1" frameborder="0" runat="server"
                    style="width: 100%; height: 100vh; position: fixed; top: 0; left: 0;" scrolling="auto"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton1" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelPR" Drag="true"
                OkControlID="btnOkayPR" PopupControlID="pnlBuscarPR"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayPR" value="Done" type="button" />
                <input id="btnCancelPR" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarPR" style="display: none;">
                <iframe id="Iframe3" frameborder="0" runat="server" style="width: 100%; height: 100vh; position: fixed; top: 0; left: 0;" scrolling="auto"></iframe>
            </div>


            <asp:LinkButton ID="LinkButton4" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                OkControlID="btnOkay" PopupControlID="pnlBuscarRubros"
                TargetControlID="LinkButton4">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarRubros" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server"
                    style="width: 100%; height: 100vh; position: fixed; top: 0; left: 0;" scrolling="auto"></iframe>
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
            <div id="PanelDOCUFIN" style="display: none">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimirHojaVida" />
            <asp:PostBackTrigger ControlID="btnImprimirFormulario" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
