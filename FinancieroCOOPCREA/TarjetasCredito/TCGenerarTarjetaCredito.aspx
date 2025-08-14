<%@ Page Language="C#" Title="Generar tarjeta de crédito" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TCGenerarTarjetaCredito.aspx.cs" Inherits="TarjetasCredito_TCGenerarTarjetaCredito" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= btnDatosSocio.UniqueID %>", "");
        }

        function cargardatos() {
            __doPostBack("<%= btnDatosSocio.UniqueID %>", "");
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
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <div style="display: none">
                <asp:Label ID="lblURL" runat="server"></asp:Label>
                <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                <asp:Label ID="lblContrasena" runat="server"></asp:Label>
            </div>
            <div class="col-10 flex-wrap">
                <asp:Label ID="Label54" runat="server" Text="Socio:" ForeColor="#000066"></asp:Label>
                <asp:Label ID="lblHeaderSocioCod" runat="server" Text="" ForeColor="#000066" Font-Bold="true"></asp:Label>
                <asp:Label ID="Label56" runat="server" Text="Cliente: " ForeColor="#000066"></asp:Label>
                <asp:Label ID="lblHeaderClienteCod" runat="server" Text="" ForeColor="#000066" Font-Bold="true"></asp:Label>
                <asp:Label ID="lblHeaderNombre" runat="server" Text="" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>
            <div class="col-10 flex-wrap">
                <asp:TabContainer ID="TabContainer1" runat="server" AutoPostBack="true" ActiveTabIndex="2" Height="530px" Width="100%" CssClass="tabs col-10 flex-wrap" OnActiveTabChanged="btnDocumentos_Click">
                    <%-- REGISTRO DE SOCIOS --%>
                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="REGISTRO DE SOCIOS" TabIndex="1">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap">
                                <div class="col-5 caja">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label24" runat="server" Text="Información del socio" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                                        <div class="col-2">
                                            <asp:Label ID="Label38" runat="server" Text="Socio:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" CssClass="col-2"></asp:TextBox>
                                            <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />
                                            <input id="Hiddeni" type="hidden" />
                                            <asp:Label ID="lblNombreSocio" runat="server"></asp:Label>
                                            <asp:Button ID="btnDatosSocio" runat="server" Text="Button" Style="display: none" OnClick="btnDatosSocio_Click" />
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label1" runat="server" Text="Código"></asp:Label>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="lblCodigoSocioTarjeta" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label2" runat="server" Text="Estado:"></asp:Label>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="lblEstado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label19" runat="server" Text="Tipo identificación:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlTipoIdentificacion" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label3" runat="server" Text="Identificación:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtIdentificacion" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label22" runat="server" Text="Cuentas:"></asp:Label>
                                        </div>
                                        <div class="col-3">

                                            <asp:DropDownList ID="ddlCuentasSocio" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label20" runat="server" Text="Nacionalidad:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlNacionalidad" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label4" runat="server" Text="Primer nombre:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtPrimerNombre" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label5" runat="server" Text="Segundo nombre:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtSegundoNombre" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label6" runat="server" Text="Primer apellido:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtPrimerApellido" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label7" runat="server" Text="Segundo apellido:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtSegundoApellido" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label8" runat="server" Text="Genero:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlGenero" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label9" runat="server" Text="Fecha nacimiento:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtFechaNacimiento" CssClass="col-5" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label10" runat="server" Text="Estado civil:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlEstadoCivil" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label11" runat="server" Text="Correo electrónico:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtCorreoElectronico" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label21" runat="server" Text="Ingresos:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlTipoIngresos" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label23" runat="server" Text="Total Ingresos:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtToalIngresos" CssClass="col-3 txt-align-right" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label12" runat="server" Text="Profesión:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlProfesion" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label13" runat="server" Text="Nivel académico:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlNivelAcademico" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label14" runat="server" Text="Situación actual:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlSituacionActual" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label15" runat="server" Text="Actividad económica:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlActividadEconomica" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-3">
                                            <asp:Label ID="Label16" runat="server" Text="País:"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="ddlPais" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-3">
                                            <asp:Label ID="Label17" runat="server" Text="Provincia:"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="ddlProvincia" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-3">
                                            <asp:Label ID="Label18" runat="server" Text="Ciudad:"></asp:Label>
                                            <br />
                                            <asp:DropDownList ID="ddlCiudad" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevo_Click" />
                                        </div>
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnCrearCliente" runat="server" CssClass="col-10" Text="Crear Cliente" OnClick="btnCrearCliente_Click" />
                                        </div>
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnDocumentos" runat="server" CssClass="col-10" OnClick="btnDocumentos_Click" Text="Digitalización Documentos" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-5 caja">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label25" runat="server" Text="Información adicional" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label28" runat="server" Text="Dirección 1:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlDireccion1" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-5">
                                            <asp:TextBox ID="txtDireccion1" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label29" runat="server" Text="Dirección 2:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlDireccion2" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-5">
                                            <asp:TextBox ID="txtDireccion2" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label30" runat="server" Text="Teléfono 1:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlTelefono1" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-5">
                                            <asp:TextBox ID="txtTelefono1" CssClass="col-5" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label31" runat="server" Text="Teléfono 2:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:DropDownList ID="ddlTelefono2" CssClass="col-9" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-5">
                                            <asp:TextBox ID="txtTelefono2" CssClass="col-5" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <%-- CREACIÓN DE TARJETAS --%>
                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="CREACIÓN DE TARJETAS" TabIndex="2">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap">
                                <div class="col-5 caja">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label32" runat="server" Text="Datos de la tarjeta" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <div class="col-2">
                                            <asp:Label ID="Label33" runat="server" Text="Nombre del nuevo plastico:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtNombreNuevoPlastico" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label34" runat="server" Text="BIN:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtBin" CssClass="col-2" runat="server"></asp:TextBox>
                                            <asp:DropDownList ID="ddlBin" runat="server" AutoPostBack="true" CssClass="col-7" OnSelectedIndexChanged="ddlBin_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label35" runat="server" Text="Afinidad:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtAfinidad" CssClass="col-2" runat="server"></asp:TextBox>
                                            <asp:DropDownList ID="ddlAfinidad" AutoPostBack="false" CssClass="col-7" OnSelectedIndexChanged="ddlAfinidad_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label26" runat="server" Text="Vendedor:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtCodigoVendedor" CssClass="col-2" runat="server"></asp:TextBox>
                                            <asp:DropDownList ID="ddlVendedor" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlVendedor_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label36" runat="server" Text="Cupo:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtCupo" CssClass="col-2" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label37" runat="server" Text="Modo de débito:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtModoDebito" CssClass="col-2" runat="server"></asp:TextBox>
                                            <asp:DropDownList ID="ddlModoDebito" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlModoDebito_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label27" runat="server" Text="Forma de Pago:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:DropDownList ID="ddlFormaPago" runat="server">
                                                <asp:ListItem Selected="True" Value="D">Debito de la cuenta</asp:ListItem>
                                                <asp:ListItem Value="E">Efectivo</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnCrearTajeta" runat="server" Text="Crear Tarjeta" CssClass="col-10" OnClick="btnCrearTajeta_Click" />
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                            <asp:Label ID="Label39" runat="server" Text="Lista de tarjetas" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                        </div>
                                        <asp:Panel ID="pnlListaTarjetas" ScrollBars="Vertical" Height="150px" runat="server">
                                            <asp:GridView ID="grdListaTarjetas" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                                HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro.">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Id Tarjeta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblIDTarjetaGRDLSTTAR" Text='<%# Bind ("ID_TARJETA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Numero tarjeta real enmascaradas">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumTarRealEnmaGRDLSTTAR" Text='<%# Bind ("NUM_TARJETA_REAL_ENMASCARADA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Estado Cuenta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoCuentaGRDLSTTAR" Text='<%# Bind ("ESTADO_CUENTA") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Estado Plastico">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoPlasticoGRDLSTTAR" Text='<%# Bind ("ESTADO_PLASTICO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        <ItemStyle ForeColor="#000066" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>
                     <%-- DIGITALIZACIÓN --%>
                    <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="DIGITALIZACIÓN">
                        <ContentTemplate>
                                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" Width="99%" Height="99%"></iframe>
                        </ContentTemplate>
                    </asp:TabPanel>
                     <%-- INVESTIGACIÓN --%>
                    <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="INVESTIGACIÓN">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap">
                                <div class="col-5 caja">
                                    
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                            <asp:Label ID="Label43" runat="server" Text="DATOS DE INVESTIGACIÓN" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div>
                                        <div class="col-10">
                                            <asp:Label ID="Label41" runat="server" Text="ACTIVIDAD ECONÓMICA: "></asp:Label>
                                            <asp:Label ID="lblInvestActividadEconomica" runat="server" Text=""></asp:Label>
                                        </div>
                                        <div class="col-10">
                                            <asp:Label ID="Label42" runat="server" Text="INGRESO NETO DEL SOCIO: "></asp:Label>
                                            <asp:Label ID="lblInvestIngreso" runat="server" Text=""></asp:Label>
                                        </div>
                                        <div class="col-10">
                                            <asp:Label ID="Label57" runat="server" Text="BURÓ CREDITICIO-SCORE: "></asp:Label>
                                            <asp:Label ID="lblInvestBuro" runat="server" Text=""></asp:Label>
                                        </div>
                                        <div class="col-10">
                                            <asp:Label ID="Label58" runat="server" Text="CAPACIDAD DE PAGO: "></asp:Label>
                                            <asp:Label ID="lblInvestCapacidadPago" runat="server" Text=""></asp:Label>
                                        </div>
                                    </div>         
                                </div>
                                <div class="col-5 caja">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                            <asp:Label ID="Label44" runat="server" Text="ANALISIS DE LAS 5 C" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                        </div>
                                    <div>
                                        <div class="flex">
                                            <asp:Label ID="Label50" runat="server" Text="ASPECTO" CssClass="col-2" style="margin-left: auto; margin-right: auto; text-align: center;" Font-Bold="true"></asp:Label>                                
                                            <asp:Label ID="Label51" runat="server" Text="OBSERVACIÓN" CssClass="col-8" style="margin-left: auto; margin-right: auto; text-align: center;" Font-Bold="true"></asp:Label>
                                        </div>
                                        <div class="flex">
                                            <asp:Label ID="Label45" runat="server" Text="CARÁCTER: " CssClass="col-2"></asp:Label>
                                            <asp:TextBox ID="txtCaracterObservacion" runat="server" CssClass="col-8" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                        </div>
                                        <div class="flex">
                                            <asp:Label ID="Label46" runat="server" Text="CAPACIDAD DE GESTIÓN: " CssClass="col-2"></asp:Label>
                                            <asp:TextBox ID="txtCapacidadGestionObservacion" runat="server" CssClass="col-8" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                        </div>
                                        <div class="flex">
                                            <asp:Label ID="Label47" runat="server" Text="CAPITAL: " CssClass="col-2"></asp:Label>
                                            <asp:TextBox ID="txtCapitalObservacion" runat="server" CssClass="col-8" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                        </div>
                                        <div class="flex">
                                            <asp:Label ID="Label48" runat="server" Text="COLATERAL: " CssClass="col-2"></asp:Label>
                                            <asp:TextBox ID="txtCorateralObservacion" runat="server" CssClass="col-8" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                        </div>
                                        <div class="flex">
                                            <asp:Label ID="Label49" runat="server" Text="CONDICIONES: " CssClass="col-2"></asp:Label>
                                            <asp:TextBox ID="txtCondicionesObservacion" runat="server" CssClass="col-8" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                        </div>
                                    </div>         
                                </div>
                                <br />
                                <div class="col-10" style="margin-left: auto; margin-right: auto; text-align: center;">
                                   <asp:Button ID="btnInvestGuardar" CssClass="col-2" runat="server" Text="Guardar" OnClick="btnInvestGuardar_Click" style="margin-left: auto; margin-right: auto; text-align: center;" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <%-- RECOMENDACIÓN - APROBACION --%>
                    <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="RECOMENDACIÓN - APROBACION">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap">
                                <div class="col-5 caja">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label59" runat="server" Text="BIN" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                       <table>
                                             <tr>
                                             </tr>
                                             <tr>
                                                 <td><asp:Label runat="server" Text="Solicitado: "></asp:Label></td>
                                                 <td>
                                                     <asp:TextBox ID="txtAproSoliBIN" CssClass="col-2" runat="server"></asp:TextBox>
                                                     <asp:DropDownList ID="ddlAproSoliBIN" runat="server" AutoPostBack="true" CssClass="col-7" OnSelectedIndexChanged="ddlBin_SelectedIndexChanged"></asp:DropDownList>
                                                 </td>
                                             </tr>
                                             <tr>
                                                 <td><asp:Label runat="server" Text="Recomendado: "></asp:Label></td>
                                                 <td>
                                                     <asp:TextBox ID="txtAproRecomBIN" CssClass="col-2" runat="server"></asp:TextBox>
                                                     <asp:DropDownList ID="ddlAproRecomBIN" runat="server" AutoPostBack="true" CssClass="col-7" OnSelectedIndexChanged="ddlBin_SelectedIndexChanged"></asp:DropDownList>
                                                 </td>
                                             </tr>
                                             <tr>
                                                 <td><asp:Label runat="server" Text="Aprobado: "></asp:Label></td>
                                                 <td>
                                                     <asp:TextBox ID="txtAproAproBIN" CssClass="col-2" runat="server"></asp:TextBox>
                                                     <asp:DropDownList ID="ddlAproAproBIN" runat="server" AutoPostBack="true" CssClass="col-7" OnSelectedIndexChanged="ddlBin_SelectedIndexChanged"></asp:DropDownList>
                                                 </td>
                                             </tr>
                                         </table>  
                                </div>
                                <div class="col-5 caja">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label60" runat="server" Text="CUPO" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                         <table>
                                             <tr>
                                                 <td></td>
                                                 <td><asp:Label runat="server" Text="Local"></asp:Label></td>
                                                 <td><asp:Label runat="server" Text="Extranjera"></asp:Label></td>
                                             </tr>
                                             <tr>
                                                 <td><asp:Label runat="server" Text="Solicitado: "></asp:Label></td>
                                                 <td>
                                                     <asp:TextBox ID="txtAproSoliLocal" CssClass="col-10" runat="server" Text="0.00"></asp:TextBox>
                                                 </td>
                                                 <td>
                                                     <asp:TextBox ID="txtAproSoliExtran" CssClass="col-10" runat="server" Text="0.00"></asp:TextBox>
                                                 </td>
                                             </tr>
                                             <tr>
                                                 <td><asp:Label runat="server" Text="Recomendado: "></asp:Label></td>
                                                 <td>
                                                     <asp:TextBox ID="txtAproRecomLocal" CssClass="col-10" runat="server" Text="0.00"></asp:TextBox>
                                                 </td>
                                                 <td>
                                                     <asp:TextBox ID="txtAproRecomExtran" CssClass="col-10" runat="server" Text="0.00"></asp:TextBox>
                                                 </td>
                                             </tr>
                                             <tr>
                                                 <td><asp:Label runat="server" Text="Aprobado: "></asp:Label></td>
                                                 <td>
                                                     <asp:TextBox ID="txtAproAproLocal" CssClass="col-10" runat="server" Text="0.00"></asp:TextBox>
                                                 </td>
                                                 <td>
                                                     <asp:TextBox ID="txtAproAproExtran" CssClass="col-10" runat="server" Text="0.00"></asp:TextBox>
                                                 </td>
                                             </tr>
                                         </table>  
                                </div>
                                <br />
                                <div class="flex col-10">
                                    <asp:Label runat="server" CssClass="col-2" >Observaciones: </asp:Label>
                                    <asp:TextBox ID="txtRecoObservaciones" runat="server" CssClass="col-8" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                </div>
                                <br />
                                <div class="col-10" style="margin-left: auto; margin-right: auto; text-align: center;">
                                   <asp:Button ID="Button2" CssClass="col-2" runat="server" Text="Recomendar" style="margin-left: auto; margin-right: auto; text-align: center;" />
                                    <asp:Button ID="Button1" CssClass="col-2" runat="server" Text="Aprobar" style="margin-left: auto; margin-right: auto; text-align: center;" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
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
    </asp:UpdatePanel>
</asp:Content>
