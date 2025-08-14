<%@ Page Language="C#" AutoEventWireup="true" CodeFile="alumnos.aspx.cs" Inherits="Educativo_alumnos" MasterPageFile="~/principal.master" Title="" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodAlBuscar.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            document.getElementById('<%=ddlCodInstBuscar.ClientID %>').value = window.parent.document.getElementById('Hiddeni1').value;

            __doPostBack("<%= txtCodAlumno.UniqueID %>", "");
        }

        function NewExpanseOkayLG(vari) {
            if (vari == 'NAC') {
                document.getElementById('<%=txtCodLug.ClientID %>').value = document.getElementById('hidCodL').value;
                document.getElementById('<%=txtDescLugar.ClientID %>').value = document.getElementById('hidNomL').value;
            }

            if (vari == 'DIR') {
                document.getElementById('<%=txtCodDireccion.ClientID %>').value = document.getElementById('hidCodL1').value;
                document.getElementById('<%=txtDescDireccion.ClientID %>').value = document.getElementById('hidNomL1').value;
            }
        }
    </script>
    <style type="text/css">
        .auto-style40 {
            height: 26px;
        }

        .auto-style42 {
            width: 690px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelEstudiante" runat="server">
        <ContentTemplate>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 txt-align-center flex flex-align-items-center flex-just-center">
                <asp:Label ID="Label5" runat="server" Text="Mantenimiento Alumnos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label7" runat="server" Text="Unidad Educativa" CssClass="color-blue-horizon"></asp:Label>
                </div>
                <div class="col-10 flex flex-just-center">
                    <asp:DropDownList ID="ddlCodInstBuscar" runat="server" CssClass="col-4 txt-align-center" AutoPostBack="True" OnSelectedIndexChanged="ddlCodInstBuscar_SelectedIndexChanged"></asp:DropDownList>
                </div>
            </div>

            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                <div class="col-2 flex flex-wrap">
                    <div class="col-4">
                        <asp:Label ID="Label8" runat="server" Text="Código Alumno:"></asp:Label>
                    </div>
                    <div class="col-6">
                        <asp:TextBox ID="txtCodAlBuscar" runat="server" CssClass="col-5" AutoPostBack="True" OnTextChanged="txtCodAlBuscar_TextChanged"></asp:TextBox>
                        <asp:Button ID="btnBuscaSocio" runat="server" Text="..." OnClick="btnBuscaSocio_Click" />
                        <input id="Hiddeni" type="hidden" /><input id="Hiddeni1" type="hidden" />
                    </div>
                </div>
                <div class="col-7 flex flex-just-center">
                    <div class="col-1 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                    </div>
                    <div class="col-1 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" ValidationGroup="alumnos" />
                    </div>
                    <div class="col-1 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" CssClass="col-10" ValidationGroup="alumnos" />
                    </div>
                </div>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Width="100%" CssClass="tabs col-10 flex flex-wrap">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS DEL ALUMNO">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 flex flex-wrap caja">
                                <div class="col-10 flex flex-wrap flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label9" runat="server" Text="Cód. Institución Educativa:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:DropDownList ID="ddlInstitucion" runat="server" CssClass="col-9" OnSelectedIndexChanged="ddlInstitucion_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label1CA" runat="server" Text="Cód. Alumno:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtCodAlumno" runat="server" AutoPostBack="True" CssClass="col-9" OnTextChanged="txtCodAlumno_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                            ID="RequiredFieldValidator1"
                                            runat="server"
                                            Text="*"
                                            ForeColor="Red"
                                            ErrorMessage="Cod. Alumno es requerido..."
                                            ControlToValidate="txtCodAlumno"
                                            ValidationGroup="alumnos"
                                            SetFocusOnError="True"
                                            Display="Dynamic" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label1CI" runat="server" Text="Código de identificación:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:DropDownList ID="ddlTipoId" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoId_SelectedIndexChanged" CssClass="col-9"></asp:DropDownList>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label1CIDAt" runat="server" Text="Identificación: "></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtCedula" runat="server" OnTextChanged="txtCedula_TextChanged" AutoPostBack="True" CssClass="col-9"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                            ID="RequiredFieldValidator2"
                                            runat="server"
                                            Text="*"
                                            ForeColor="Red"
                                            ErrorMessage="Identificacion es requerido..."
                                            ControlToValidate="txtCedula"
                                            ValidationGroup="alumnos"
                                            SetFocusOnError="True"
                                            Display="Dynamic" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label1" runat="server" Text="Apellido Paterno:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtApe1" runat="server" CssClass="col-9"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                            ID="RequiredFieldValidator3"
                                            runat="server"
                                            Text="*"
                                            ForeColor="Red"
                                            ErrorMessage="Apellido 1 es requerido..."
                                            ControlToValidate="txtApe1"
                                            ValidationGroup="alumnos"
                                            SetFocusOnError="True"
                                            Display="Dynamic" />
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label10" runat="server" Text="Apellido Materno:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtApe2" runat="server" CssClass="col-9"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                            ID="RequiredFieldValidator4"
                                            runat="server"
                                            Text="*"
                                            ForeColor="Red"
                                            ErrorMessage="Apellido 2 es requerido..."
                                            ControlToValidate="txtApe2"
                                            ValidationGroup="alumnos"
                                            SetFocusOnError="True"
                                            Display="Dynamic" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label11" runat="server" Text="Nombres:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNombres" runat="server" CssClass="col-10"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                            ID="RequiredFieldValidator5"
                                            runat="server"
                                            Text="*"
                                            ForeColor="Red"
                                            ErrorMessage="Nombres es requerido..."
                                            ControlToValidate="txtNombres"
                                            ValidationGroup="alumnos"
                                            SetFocusOnError="True"
                                            Display="Dynamic" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label12" runat="server" Text="Estado Civil:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:DropDownList ID="ddlEstadoCivil" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlEstadoCivil_SelectedIndexChanged" CssClass="col-9"></asp:DropDownList>
                                    </div>
                                    <div class="col-1">
                                        <asp:Label ID="Label13" runat="server" Text="Género:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:RadioButton ID="rdMasculino" runat="server" CssClass="txt-small" GroupName="ban" Checked="True" Text="Masculino" />
                                        <asp:RadioButton ID="rdFemenino" runat="server" CssClass="txt-small" GroupName="ban" Text="Femenino" />
                                    </div>
                                    <div class="col-1">
                                        <asp:Label ID="Label6" runat="server" Text="Becas: "></asp:Label>
                                    </div>
                                    <div class="col-1">
                                        <asp:DropDownList ID="ddlBecas" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label14" runat="server" Text="Lugar de Nacimiento:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCodLug" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:TextBox ID="txtDescLugar" runat="server" CssClass="col-7" Enabled="False"></asp:TextBox>
                                        <asp:Button ID="btnBuscaLugar" runat="server" Text="..." OnClick="btnBuscaLugar_Click" />
                                        <input id="hidCodL" type="hidden" />
                                        <input id="hidNomL" type="hidden" />
                                        <asp:RequiredFieldValidator
                                            ID="RequiredFieldValidator6"
                                            runat="server"
                                            Text="*"
                                            ForeColor="Red"
                                            ErrorMessage="Lugar de nacimiento es requerido..."
                                            ControlToValidate="txtCodLug"
                                            ValidationGroup="alumnos"
                                            SetFocusOnError="True"
                                            Display="Dynamic" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label15" runat="server" Text="Nacionalidad:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtNacionalidad" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label16" runat="server" Text="Fecha de Nacimiento:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtFechaNacimiento" runat="server" CssClass="col-7"></asp:TextBox>
                                        <asp:RequiredFieldValidator
                                            ID="RequiredFieldValidator7"
                                            runat="server"
                                            Text="*"
                                            ForeColor="Red"
                                            ErrorMessage="Fecha de Nacimiento es requerido..."
                                            ControlToValidate="txtFechaNacimiento"
                                            ValidationGroup="alumnos"
                                            SetFocusOnError="True"
                                            Display="Dynamic" />
                                    </div>
                                </div>
                            </div>


                            <div class="col-5 caja">
                                <div class="col-10 flex flex-wrap flex-align-items-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label17" runat="server" Text="Lugar Dirección:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCodDireccion" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:TextBox ID="txtDescDireccion" runat="server" CssClass="col-7" Enabled="False"></asp:TextBox>
                                        <asp:Button ID="btnLugarDir" runat="server" Text="..." OnClick="btnLugarDir_Click" />
                                        <input id="hidCodL1" type="hidden" />
                                        <input id="hidNomL1" type="hidden" />
                                        <asp:RequiredFieldValidator
                                            ID="RequiredFieldValidator8"
                                            runat="server"
                                            Text="*"
                                            ForeColor="Red"
                                            ErrorMessage="Lugar Direccion es requerido..."
                                            ControlToValidate="txtCodDireccion"
                                            ValidationGroup="alumnos"
                                            SetFocusOnError="True"
                                            Display="Dynamic" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label18" runat="server" Text="Latitud:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtLatitud" runat="server" CssClass="col-5"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label19" runat="server" Text="Longitud:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtLongitud" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label20" runat="server" Text="Calle Principal:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtCallePrincipal" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label21" runat="server" Text="Calle Secundaria:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtCalleSecundaria" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label22" runat="server" Text="Número de casa:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtNumCasa" runat="server" CssClass="col-5"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label23" runat="server" Text="Sector:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtSector" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label24" runat="server" Text="Barrio:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtBarrio" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label25" runat="server" Text="Referencia:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtReferencia" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label26" runat="server" Text="Celular 1:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtCel1" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label27" runat="server" Text="Celular 2:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtCel2" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label28" runat="server" Text="Teléfono Convencional:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtTelefono" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label29" runat="server" Text="E-mail:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label30" runat="server" Text="Tipo Sangre:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtTipoSangre" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="Label31" runat="server" Text="Habilidades Especiales:"></asp:Label>
                                    </div>
                                    <div class="col-1">
                                        <asp:CheckBox ID="chkHabEsp" runat="server" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label32" runat="server" Text="Observaciones:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtObservaciones" runat="server" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="DATOS DE LOS PADRES">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: solid 1px #c2c2c2">
                                    <asp:Label ID="Label2" runat="server" Text="Datos del Padre" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label33" runat="server" Text="Código de Identificación:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:DropDownList ID="ddlCodIdPadre" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCodIdPadre_SelectedIndexChanged" CssClass="col-9"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label3NumId" runat="server" Text="Número de Identificación:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNumIdPadre" runat="server" OnTextChanged="txtNumIdPadre_TextChanged" CssClass="col-3" AutoPostBack="True"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label3AP1" runat="server" Text="Apellido 1:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtApe1Padre" runat="server" CssClass="col-7"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label3AP2" runat="server" Text="Apellido 2:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtApe2Padre" runat="server" CssClass="col-7"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label3Nom" runat="server" Text="Nombres:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNombresPadre" runat="server" CssClass="col-8"></asp:TextBox>
                                    </div>
                                </div>

                            </div>

                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: solid 1px #c2c2c2">
                                    <asp:Label ID="Label3" runat="server" Text="Datos de la Madre" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label34" runat="server" Text="Código de Identificación:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:DropDownList ID="ddlCodIdMadre" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCodIdMadre_SelectedIndexChanged" CssClass="col-9"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label35" runat="server" Text="Número de Identificación:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNumIdMadre" runat="server" OnTextChanged="txtNumIdMadre_TextChanged" CssClass="col-3" AutoPostBack="True"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label36" runat="server" Text="Apellido 1:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtApe1Madre" runat="server" CssClass="col-7"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label37" runat="server" Text="Apellido 2:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtApe2Madre" runat="server" CssClass="col-7"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label38" runat="server" Text="Nombres:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNombresMadre" runat="server" CssClass="col-8"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="DATOS DE LA FACTURA">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-just-center">
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label39" runat="server" Text="Número de Identificación:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtIdFactura" runat="server" CssClass="col-5"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label4" runat="server" Text="Nombre:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtNombreFactura" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label40" runat="server" Text="Dirección:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtDireccion" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label41" runat="server" Text="Teléfono:"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:TextBox ID="txtTelefonoFactura" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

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
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>

    </asp:UpdatePanel>
</asp:Content>
