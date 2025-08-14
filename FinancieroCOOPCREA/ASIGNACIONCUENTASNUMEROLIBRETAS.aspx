<%@ Page Title="Creación de Cuentas" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ASIGNACIONCUENTASNUMEROLIBRETAS.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>
<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function CargarDatos() {
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtSocio.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function Cancelar() {
            document.getElementById('<%=txtSocio.ClientID %>').value = "";
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function OkayAsigNumCuenta() {
        }
        function cancelAsigNumCuenta() {
            window.parent.document.getElementById('btnOkay1').click();
        }
        function OkayEditarInfo() {
        }
        function cancelEditarInfo() {
            window.parent.document.getElementById('btnOkay2').click();
        }
        function OkayEditarInfoFirmantes() {
        }
        function cancelEditarInfoFirmantes() {
            window.parent.document.getElementById('btnOkay3').click();
        }

        function cancelMenorEdad() {
            window.parent.document.getElementById('btnOkay4').click();
        }



        function OkayEditarInfoAPP() { }

        function cancelEditarInfoAPP() {
            window.parent.document.getElementById('btnOkay3APP').click();
        }

        function NewExpanseOkayi() {
            var lblValor = document.getElementById('<%=txtAux.ClientID%>').value;

            if (lblValor.length == 0) {
                return;
            }
            if (lblValor == 1) {
                document.getElementById('<%=txtcodigoSocioCta.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
                __doPostBack("<%= btnBuscaDatosSocioCta.UniqueID %>", "");
            }
            else {
                document.getElementById('<%=txtCodSocioAPPWEB.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
                __doPostBack("<%= btnBuscaDatosSocioAPPWEB.UniqueID %>", "");
            }
        }

        function NewExpanseOkayLG(vari) {
            if (vari == 'CTA') {
                document.getElementById('<%=txtLugarDireccionCtaAPP.ClientID %>').value = document.getElementById('hidCodL').value;
                document.getElementById('<%=txtNombreLugarCtaAPP.ClientID %>').value = document.getElementById('hidNomL').value;
            }

            if (vari == 'CUENTA') {
                document.getElementById('<%=txtDireccion.ClientID %>').value = document.getElementById('hidCodLCta').value;
                document.getElementById('<%=txtNombreDireccionCta.ClientID %>').value = document.getElementById('hidNomLCta').value;
            }
        }

        function CargarDatosSocioAPPWEB() {
            __doPostBack("<%= btnBuscaDatosSocioAPPWEB.UniqueID %>", "");
        }

        function CargarDatosSocioCta() {
            __doPostBack("<%= btnBuscaDatosSocioCta.UniqueID %>", "");
        }


        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />

            <div class="col-10 txt-align-center">
                <asp:Label ID="Label1" runat="server" Text="Creación de Cuentas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center" style="display: none">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Moneda:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtMoneda_TextChanged" TabIndex="1"></asp:TextBox>
                            <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged"></asp:DropDownList>
                            <asp:Label ID="lblMenMoneda" runat="server" ForeColor="#FF6600"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Socio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtSocio" OnBlur="CargarDatos()" runat="server" CssClass="col-2" TabIndex="2"></asp:TextBox>

                            <asp:TextBox ID="txtCliente" runat="server" CssClass="col-6"></asp:TextBox>

                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();" PopupControlID="panelSocios"
                                TargetControlID="btnBuscaSocio">
                            </asp:ModalPopupExtender>
                            <input id="Hidden1" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Numero Id:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCedula" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="lblCanalAuto" runat="server" Text="Canal: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlCanalAuto" runat="server" CssClass="col-3">
                                <asp:ListItem Selected="True" Value="0">Seleccinar</asp:ListItem>
                                <asp:ListItem Value="T">TRADICIONAL</asp:ListItem>
                                <asp:ListItem Value="E">ELECTRONICA</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center flex-align-content-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Button ID="btnAsignacionAutomatica" OnClick="btnAsignacionAutomatica_Click" CssClass="col-10 caja" runat="server" Text="Asignacion de Cuentas" />
                        </div>
                    </div>
                </div>

                <div class="col-6 caja">
                    <div class="col-10 flex flex-wrap flex-just-center">
                        <div class="col-3 txt-align-center caja">
                            <asp:Label ID="Label5" runat="server" Text="Foto"></asp:Label>
                            <br />
                            <asp:Image ID="imgFoto" runat="server" Height="100px" Width="100px" />
                        </div>

                        <div class="col-4 txt-align-center caja">
                            <asp:Label ID="Label6" runat="server" Text="Firma"></asp:Label>
                            <br />
                            <asp:Image ID="imgFirma" runat="server" CssClass="col-10" Height="100px" />
                            <asp:TextBox ID="txtAux" runat="server" Style="display: none"></asp:TextBox>
                        </div>

                        <div class="col-3 txt-align-center caja">
                            <asp:Label ID="Label59" runat="server" Text="Nivel de Riesgo"></asp:Label>
                            <br />
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label60" runat="server" Text="Valor:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtValorRiesgo" runat="server" CssClass="col-4"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label61" runat="server" Text="Descripción:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDesRiesgo" runat="server" CssClass="col-6"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-3 txt-align-center" style="display: none">
                            <asp:Label ID="Label7" runat="server" Text="Cédula"></asp:Label>
                            <br />
                            <asp:Image ID="imgCedula" runat="server" CssClass="col-10" Height="100%" />
                        </div>
                    </div>
                </div>
            </div>

            <div id="divCuentasSocios" runat="server" class="col-10 caja">

                <!--CUENTAS DEL SOCIO-->
                <div class="col-10 flex flex-just-s-between">
                    <asp:Label ID="Label8" runat="server" Text="Cuentas Asignadas Al Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    <div class="col-1 caja">
                        <asp:Button ID="cmdNuevo" runat="server" CssClass="col-10" OnClick="cmdNuevo_Click" Text="Nuevo" />
                    </div>
                    <div class="col-1 caja">
                        <asp:Button ID="btnImprimirContarato" runat="server" CssClass="col-10" Text="Imp.Contrato" OnClick="btnImprimirContarato_Click" ValidationGroup="S" />
                    </div>
                </div>


                <div class="col-10 tablaFija" style="overflow-y: scroll; height: 140px; margin-top: 5px">
                    <asp:GridView ID="grdCuentas" runat="server" Width="100%"
                        AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                        OnRowCommand="grdCuentas_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelecImp"
                                        runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecImp_CheckedChanged" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="nombre_producto" HeaderText="Producto" />
                            <asp:BoundField DataField="cuen_numero_cuenta" HeaderText="Num. Cuenta." />
                            <asp:BoundField DataField="cuen_numero_libreta" HeaderText="Num. Libreta." />
                            <asp:BoundField DataField="tipo_firm_codigo" HeaderText="Tipo. Firmante." />
                            <asp:BoundField DataField="cuen_nombre" HeaderText="Nombre Cuen." />
                            <asp:BoundField DataField="cuen_cedula_bene" HeaderText="Ced. Beneficiario" />
                            <asp:BoundField DataField="cuen_nombre_bene" HeaderText="Nom. Beneficiario" />
                            <asp:BoundField DataField="canal" HeaderText="Canal" />
                            <asp:TemplateField HeaderText="Datos" Visible="false">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtCodProducto" Text='<%# Eval("codigo_producto") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtNumCuenta" Text='<%# Eval("cuen_numero_cuenta") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtCuenNombre" Text='<%# Eval("cuen_nombre") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtCuenCedulaBene" Text='<%# Eval("cuen_cedula_bene") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtCuenNombreBene" Text='<%# Eval("cuen_nombre_bene") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtTipoCuenta" Text='<%# Eval("tipo_cuenta") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtFechaApertura" Text='<%# Eval("cuen_fecha_apertura") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtCanalGRD" Text='<%# Eval("canal") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtApoderado" Text='<%# Eval("Apoderado") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtInterdicto" Text='<%# Eval("Interdicto") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtApodInterdictoID" Text='<%# Eval("Id_Apod_Interdic") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtApodInterdictoNOM" Text='<%# Eval("Nomb_Apod_Interdic") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtCodMenor" Text='<%# Eval("cod_menor_edad") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtTipoFirmCod" Text='<%# Eval("tipo_firm_codigo") %>' Visible="false" runat="server"></asp:TextBox>
                                    
                                    <asp:TextBox ID="txtCodSucApertura" Text='<%# Eval("codigo_sucursal") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtNomUsuApertura" Text='<%# Eval("nombre_usu_apertura") %>' Visible="false" runat="server"></asp:TextBox>
                                    <asp:TextBox ID="txtUsuImpCargo" Text='<%# Eval("usu_imp_cargo") %>' Visible="false" runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:ButtonField CommandName="cuentasAPPWEB" Text="Admin.Cuentas APP-WEB" />
                            <asp:ButtonField CommandName="verfirmantes" Text="Ver Firmantes" />
                            <asp:ButtonField CommandName="asignumcuentas" Text="Asig. # Libreta" Visible="false" />
                            <asp:ButtonField CommandName="editar" Text="Editar" />
                        </Columns>
                    </asp:GridView>
                </div>

                <!--FIRMANTES DE LA CUENTA-->
                <div class="col-10" id="divFirmantesCuenta" runat="server">
                    <div class="col-10  flex flex-just-s-between" style="margin-top: 5px">
                        <asp:Label ID="Label9" runat="server" Text="Firmantes de la Cuenta" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        <asp:Button ID="cmdNuevoFirm" runat="server" OnClick="cmdNuevoFirm_Click" Text="Nuevo" />
                    </div>

                    <div class="col-10 tablaFija" style="overflow-y: scroll; height: 100px; margin-top: 5px">
                        <asp:GridView ID="grdFirmantes" runat="server" Width="100%" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                            AutoGenerateColumns="False" OnRowCommand="grdFirmantes_RowCommand" OnRowDataBound="grdFirmantes_RowDataBound" EmptyDataText="No hay firmantes...">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:BoundField DataField="iden_codigo" HeaderText="Cod. Ident." />
                                <asp:BoundField DataField="firm_numero_id" HeaderText="# Identificación" />
                                <asp:BoundField DataField="firm_apellido_pat" HeaderText="Apellido Paterno" />
                                <asp:BoundField DataField="firm_apellido_mat" HeaderText="Apellido Materno" />
                                <asp:BoundField DataField="firm_nombres" HeaderText="Nombres" />
                                <asp:BoundField DataField="firm_principal" HeaderText="Tipo Firmante" />
                                <asp:TemplateField HeaderText="Info" Visible="False">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCodProducto" Text='<%# Eval("Codigo_producto") %>' Visible="false" runat="server"></asp:TextBox>
                                        <asp:TextBox ID="txtNumCuenta" Text='<%# Eval("CuenNumeroCuenta") %>' Visible="false" runat="server"></asp:TextBox>
                                        <asp:TextBox ID="txtCedFirmante" Text='<%# Eval("firm_numero_id") %>' Visible="false" runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:ButtonField CommandName="editar" Text="Editar" />
                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#990033" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!--CUENTAS APP WEB-->
                <div class="col-10" id="divCuentasAPPWEB" runat="server">
                    <div class="col-10  flex flex-just-s-between" style="margin-top: 5px">
                        <asp:Label ID="Label47" runat="server" Text="Cuentas APP WEB" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>

                        <asp:Button ID="btnNewCuentasAPPWEB" runat="server" Text="Nuevo" OnClick="btnNewCuentasAPPWEB_Click" />
                    </div>

                    <div class="col-10 tablaFija" style="overflow-y: scroll; height: 100px; margin-top: 5px">
                        <asp:GridView ID="grdCuentasAPPWEB" runat="server" Width="100%" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                            AutoGenerateColumns="False" OnRowCommand="grdCuentasAPPWEB_RowCommand" EmptyDataText="No ha encontrado ningun registro...">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelec"
                                            runat="server" AutoPostBack="true" OnCheckedChanged="chkSelec_CheckedChanged" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Codigo Socio" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDCUENAPPWEB" Text='<%# Eval ("codigo_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Ident.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIdentificacionGRDCUENAPPWEB" Text='<%# Eval ("identificacion") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Identificación">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroIdenGRDCUENAPPWEB" Text='<%# Eval ("firm_numero_id") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Apellido Paterno">
                                    <ItemTemplate>
                                        <asp:Label ID="lblApellidoPaternoGRDCUENAPPWEB" Text='<%# Eval ("firm_apellido_pat") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Apellido Materno">
                                    <ItemTemplate>
                                        <asp:Label ID="lblApellidoMaternoGRDCUENAPPWEB" Text='<%# Eval ("firm_apellido_mat") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombres">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombresGRDCUENAPPWEB" Text='<%# Eval ("firm_nombres") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Firmante" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoFirmaGRDCUENAPPWEB" Text='<%# Eval ("firm_principal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Ident." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoIdenGRDCUENAPPWEB" Text='<%# Eval ("iden_codigo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Lugar Dir." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLugarDireccionGRDCUENAPPWEB" Text='<%# Eval ("firm_lugar_dir") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Calle Principal" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCallePrincipalGRDCUENAPPWEB" Text='<%# Eval ("firm_calle_prin") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Calle Secundaria" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCalleSecundariaGRDCUENAPPWEB" Text='<%# Eval ("firm_calle_secu") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sector" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSectorGRDCUENAPPWEB" Text='<%# Eval ("firm_sector") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Casa" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCasaGRDCUENAPPWEB" Text='<%# Eval ("firm_numerocasa") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Telefono" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTelefonoGRDCUENAPPWEB" Text='<%# Eval ("firm_telefonos") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sexo" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSexoGRDCUENAPPWEB" Text='<%# Eval ("firm_sexo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Es Socio" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEsSocioGRDCUENAPPWEB" Text='<%# Eval ("es_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="E-mail" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmailGRDCUENAPPWEB" Text='<%# Eval ("e_mail") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre Lugar" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreLugarGRDCUENAPPWEB" Text='<%# Eval ("NOMBRE_LUGAR_DIR") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Codigo Socio Titular" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioTitularGRDCUENAPPWEB" Text='<%# Eval ("codigo_socio_titular") %>' runat="server"></asp:Label>
                                        <asp:Label ID="lblTIpoUsauarioGRDCUENAPPWEB" Text='<%# Eval ("tipo_usuario") %>' runat="server"></asp:Label>
                                        <asp:Label ID="lblUsuarioGRDCUENAPPWEB" Text='<%# Eval ("usuario") %>' runat="server"></asp:Label>
                                        <asp:Label ID="lblClaveGRDCUENAPPWEB" Text='<%# Eval ("clave") %>' runat="server"></asp:Label>
                                        <asp:Label ID="lblEstadoGRDCUENAPPWEB" Text='<%# Eval ("estado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Info" Visible="False">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCodProductoGRDCUENAPPWEB" Text='<%# Eval("Codigo_producto") %>' Visible="false" runat="server"></asp:TextBox>
                                        <asp:TextBox ID="txtNumCuentaGRDCUENAPPWEB" Text='<%# Eval("CuenNumeroCuenta") %>' Visible="false" runat="server"></asp:TextBox>
                                        <asp:TextBox ID="txtCedFirmanteGRDCUENAPPWEB" Text='<%# Eval("firm_numero_id") %>' Visible="false" runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:ButtonField CommandName="editar" Text="Editar" />
                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#cc0000" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="panelSocios" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=1&producto=1&moneda=1&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click"
                Style="display: none" />

            <asp:LinkButton ID="LinkButton1" Style="display: none;" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel1" Drag="true"
                OkControlID="btnOkay1" OnCancelScript="cancelAsigNumCuenta();"
                OnOkScript="OkayAsigNumCuenta();" PopupControlID="pnlAsigNumCuentas"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>

            <!--ASIGANCION NUMERO DE LIBRESTAS-->
            <asp:Panel ID="pnlAsigNumCuentas" runat="server" CssClass="modal">
                <div id="DivEfectivo" style="top: 0px; left: 0px" class="modal-container col-4">
                    <div class="modal-header" id="PopupHeader">
                        <div class="TitlebarLeft">
                            <h2>Asignación Número Libreta</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelAsigNumCuenta();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-just-s-between flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label10" runat="server" Text="Número Libreta"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtNumCuentaAsigLib" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label ID="Label11" runat="server" Text="Codigo Producto"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtCodProdAsigLib" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 20px">
                                    <div class="col-3">
                                        <asp:Label ID="Label12" runat="server" Text="Número de Libreta:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:TextBox ID="txtNumLibreta" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                                    <asp:Label ID="lblMensaje2" runat="server" ForeColor="Red" Style="font-size: large; font-weight: 700; font-family: 'Times New Roman', Times, serif"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 20px">
                                    <div class="col-2 caja">
                                        <input id="btnOkay1" style="display: none;" value="Aceptar" type="button" class="col-10" />
                                        <asp:Button ID="bntOk11" runat="server" CssClass="col-10" Text="Aceptar" OnClick="bntOk11_Click" />
                                    </div>
                                    <div class="col-1 caja" style="display: none">
                                        <input id="btnCancel1" value="Cancelar" type="button" />
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </asp:Panel>

            <asp:LinkButton ID="LinkButton2" Style="display: none;" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel2" Drag="true"
                OkControlID="btnOkay2" OnCancelScript="cancelEditarInfo();"
                OnOkScript="OkayEditarInfo();" PopupControlID="pnlEditarInformacion"
                TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>

            <!--CREAR O EDITAR LA INFORMACION DE LA CUENTA-->
            <asp:Panel ID="pnlEditarInformacion" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-4">
                    <div class="modal-header" id="Div2">
                        <div class="TitlebarLeft">
                            <h2>Crear o Editar la Información de la Cuenta</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelEditarInfo();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <div class="col-10" style="display: none">
                                    <asp:TextBox ID="txtNumCuentEditInfo" runat="server" Visible="False"></asp:TextBox>
                                    <asp:TextBox ID="txtCodProdEditInf" runat="server" Visible="False"></asp:TextBox>
                                </div>

                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="lblInfo" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label13" runat="server" Text="Código Producto:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtProducto" runat="server" CssClass="col-3" AutoPostBack="True" OnTextChanged="txtProducto_TextChanged"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label14" runat="server" Text="Producto:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:DropDownList ID="cmbProducto" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbProducto_SelectedIndexChanged" CssClass="col-6"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label24" runat="server" Text="Tipo Cuenta:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:DropDownList ID="ddlTipoCuenta" runat="server" CssClass="col-6" OnTextChanged="ddlTipoCuenta_TextChanged" AutoPostBack="True">
                                            <asp:ListItem Value="PR">PRINCIPAL</asp:ListItem>
                                            <asp:ListItem Value="RP">MENOR DE EDAD</asp:ListItem>
                                            <asp:ListItem Value="OT">OTROS</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtCedulaMenor" runat="server" AutoPostBack="True" Style="display: none;"></asp:TextBox>
                                        <asp:Button ID="btnCargaMenoresEdad" runat="server" CssClass="botonesAbrePopUp" Text="..." OnClick="btnCargaMenoresEdad_Click" Visible="false" />
                                        <asp:Label ID="lblCodMenorEdad" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblCuentaAhorro" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblPersJuridica" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblCodProdAhorro" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblTipoCuenta" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblCuenNombre" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblCuenCedulaBene" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblCuenNombreBene" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblFechaApertura" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblApoderado" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblInterdicto" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblIdApodIterdicto" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblNombApodIterdicto" runat="server" Style="display: none"></asp:Label>
                                        <asp:Label ID="lblTipoEdadSocio" runat="server" Style="display: none"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label58" runat="server" Text="Canal:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:DropDownList ID="ddlCanal" runat="server" CssClass="col-6">
                                            <asp:ListItem Selected="True" Value="0">Seleccinar</asp:ListItem>
                                            <asp:ListItem Value="T">TRADICIONAL</asp:ListItem>
                                            <asp:ListItem Value="E">ELECTRONICA</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label57" runat="server" Text="Motivo:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:RadioButtonList ID="rblMotivo" runat="server" RepeatDirection="Horizontal" CssClass="col-9 txt-small">
                                            <asp:ListItem Selected="True" Value="NORMAL">NORMAL</asp:ListItem>
                                            <asp:ListItem Value="RECAUDACION">RECAUDACIÓN</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label15" runat="server" Text="Sinonimo de la Cuenta:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtSinonimoCuenta" runat="server" CssClass="col-6"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label16" runat="server" Text="Cédula del Beneficiario:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCedulaBeneficiario" runat="server" CssClass="col-6"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label17" runat="server" Text="Nombre del Beneficiario:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNombreBeneficiario" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label18" runat="server" Text="Firmante:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:DropDownList ID="cmbFirmantes" runat="server" CssClass="col-6"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <asp:Label ID="lblMensaje" runat="server" ForeColor="Red" Style="font-size: x-large; font-weight: 700; font-family: 'Times New Roman', Times, serif"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <input id="btnOkay2" style="display: none;" value="Aceptar" type="button" />
                                        <asp:Button ID="btnOk22" runat="server" Text="Aceptar" CssClass="col-10" OnClick="btnOk22_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <input id="btnCancel2" value="Cancelar" class="bg-high-blue col-10" type="button" />
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlMenorEdad" runat="server" CssClass="modal">
                <div id="Div5" style="" class="modal-container col-4">
                    <div class="modal-header  txt-align-left">
                        <asp:Label ID="Label52" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Menores de Edad"></asp:Label>
                        <%--                            <div class="TitlebarLeft">
                                <h3>Socios Menores de Edad</h3>
                            </div>--%>
                        <div class="TitlebarRight" onclick="cancelMenor();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div style="overflow-y: scroll; height: 150px; width: 100%" class="tablaFija">
                            <asp:GridView ID="grdMenorEdad"
                                runat="server" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" OnRowCommand="grdMenorEdad_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod.Menor Edad" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodMenorEdad" Text='<%# Eval("COD_SOCIO_MENOR_EDAD") %>' Visible="true" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="C.I Menor Edad" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCiMenor" Text='<%# Eval("CI_MENOR_EDAD") %>' Visible="true" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Nombres" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreMenor" Text='<%# Eval("NOMBRE_MENOR") %>' Visible="true" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha. Nac." Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaNaMenor" Text='<%# Convert.ToDateTime(Eval ("FEC_NAC_MENOR")).ToString("dd/MM/yyyy") %>' Visible="true" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                </Columns>

                            </asp:GridView>
                        </div>
                        <input id="btnOkay4" style="display: none;" value="Aceptar" type="button" class="col-10" />
                    </div>
                </div>
            </asp:Panel>
            <asp:LinkButton ID="LinkButton5" Style="display: none" runat="server">....</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender8" TargetControlID="LinkButton5"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkay4"
                PopupControlID="pnlMenorEdad" runat="server">
            </asp:ModalPopupExtender>

            <asp:LinkButton ID="LinkButton3" Style="display: none;" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel3" Drag="true"
                OkControlID="btnOkay3" OnCancelScript="cancelEditarInfoFirmantes();"
                OnOkScript="OkayEditarInfoFirmantes();" PopupControlID="pnlNEWEditarFirmantes"
                TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>

            <!-- CREAR O EDITAR LA INFORMACION DE LOS FIRMANTES-->
            <asp:Panel ID="pnlNEWEditarFirmantes" runat="server" CssClass="modal">
                <div id="Div3" style="" class="modal-container">
                    <div class="modal-header" id="Div4">
                        <div class="TitlebarLeft">
                            <h3>Crear o Editar la Información de los Firmantes</h3>
                        </div>
                        <div class="TitlebarRight" onclick="cancelEditarInfoFirmantes();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">

                        <div class="col-10" style="display: none">
                            <asp:TextBox ID="txtCedulaAntFirm" runat="server" Visible="False"></asp:TextBox>
                            <asp:TextBox ID="txtNumCuentEditInfoFirm" runat="server" Visible="False"></asp:TextBox>
                            <asp:TextBox ID="txtCodProdEditInfFirm" runat="server" Visible="False"></asp:TextBox>
                        </div>

                        <div class="col-10 txt-align-left">
                            <asp:Label ID="lblInfoFirm" runat="server" CssClass="txt-big" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label48" runat="server" Text="Es Socio:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:RadioButtonList ID="rblEsSocioCuentas" AutoPostBack="true" CssClass="col-6 txt-small" RepeatDirection="Horizontal" TextAlign="Right" OnSelectedIndexChanged="rblEsSocioCuentas_SelectedIndexChanged" runat="server">
                                    <asp:ListItem Selected="True" Value="S">SI</asp:ListItem>
                                    <asp:ListItem Value="N">NO</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>

                        <div id="divCodigoSocioCuentas" runat="server" class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label49" runat="server" Text="Socio:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtcodigoSocioCta" runat="server" CssClass="col-2" Font-Bold="true" onBlur="CargarDatosSocioCta()"></asp:TextBox>
                                <asp:Button ID="btnBuscaSocioCta" runat="server" Text="..." OnClick="btnBuscaSocioCta_Click" />
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtcodigoSocioCta" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                                <asp:ModalPopupExtender ID="ModalPopupExtender7" runat="server"
                                    BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCanceli" OkControlID="btnOkayi"
                                    PopupControlID="Div1Socio" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                                    TargetControlID="Button3">
                                </asp:ModalPopupExtender>
                                <input id="HiddenCta" type="hidden" />
                                <asp:Button ID="Button3" runat="server" Text="Button" Style="display: none" />
                                <asp:Button ID="btnBuscaDatosSocioCta" runat="server" Text="Button" Style="display: none" OnClick="btnBuscaDatosSocioCta_Click" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label19" runat="server" Text="Codigo Cédula:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:DropDownList ID="cmbTipoCedula" runat="server" CssClass="col-6">
                                    <asp:ListItem Value="C">Cedula</asp:ListItem>
                                    <asp:ListItem Value="R">Ruc</asp:ListItem>
                                    <asp:ListItem Value="P">Pasaporte</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label20" runat="server" Text="# Cédula:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCedulaFirm" runat="server" CssClass="col-6"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label21" runat="server" Text="Apellido Paterno:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtApellidoPF" runat="server" CssClass="col-6"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label22" runat="server" Text="Apellido Materno:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtApellidoMF" runat="server" CssClass="col-6"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label23" runat="server" Text="Nombres:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtNombres" runat="server" CssClass="col-6"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label51" runat="server" Text="Lugar Dirección:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtDireccion" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                <asp:TextBox ID="txtNombreDireccionCta" runat="server" Enabled="false" CssClass="col-5"></asp:TextBox>
                                <asp:Button ID="btnBuscaLugarSocioCta" runat="server" Text="..." OnClick="btnBuscaLugarSocioCta_Click" />
                                <input id="hidCodLCta" type="hidden" />
                                <input id="hidNomLCta" type="hidden" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label25" runat="server" Text="Calle Principal:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCallePrincipal" runat="server" CssClass="col-6"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label26" runat="server" Text="Número Casa:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtNumeroCasa" runat="server" CssClass="col-2"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label27" runat="server" Text="Calle Segundaria:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCalleSegundaria" runat="server" CssClass="col-6"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label28" runat="server" Text="Sector:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtSector" runat="server" CssClass="col-6"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label29" runat="server" Text="Celular:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtTelefonos" runat="server" CssClass="col-6" MaxLength="10"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label50" runat="server" Text="E-mail:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtEmailCta" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label30" runat="server" Text="Sexo:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:RadioButtonList ID="optSexo" runat="server" CssClass="col-6 txt-small" RepeatDirection="Horizontal">
                                    <asp:ListItem Value="M">Masculino</asp:ListItem>
                                    <asp:ListItem Value="F">Femenino</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label31" runat="server" Text="Tipo Firmante:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:RadioButtonList ID="optTipoFirmante" runat="server" RepeatDirection="Horizontal" CssClass="col-6 txt-small">
                                    <asp:ListItem Value="1">Principal</asp:ListItem>
                                    <asp:ListItem Value="0">Adicional</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                            <asp:Label ID="lblMensaje0" runat="server" ForeColor="Red" Style="font-size: x-large; font-weight: 700; font-family: 'Times New Roman', Times, serif"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <input id="btnOkay3" style="display: none;" value="Aceptar" type="button" class="col-10" />
                                <asp:Button ID="btnOkay33" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnOkay33_Click" />
                            </div>
                            <div class="col-2 caja" id="divNuevoCta" runat="server">
                                <asp:Button ID="btnNuevoCta" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevoCta_Click" />
                            </div>
                            <div class="col-2 caja" style="display: none">
                                <input id="btnCancel3" value="Cancelar" type="button" class="col-10 bg-high-blue" />
                            </div>
                        </div>

                    </div>
                </div>
            </asp:Panel>
            <asp:LinkButton ID="LinkButton4" Style="display: none;" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel3APP" Drag="true"
                OkControlID="btnOkay3APP" OnCancelScript="cancelEditarInfoAPP();"
                OnOkScript="OkayEditarInfoAPP();" PopupControlID="pnlCuentasAPPWEB"
                TargetControlID="LinkButton4">
            </asp:ModalPopupExtender>
            <!-- CREAR O EDITAR LA INFORMACION DE LAS CUENTAS APP WEB-->
            <asp:Panel ID="pnlCuentasAPPWEB" runat="server" CssClass="modal">
                <div id="DivAPP1" style="" class="modal-container col-8">
                    <div class="modal-header" id="DivAPP2">
                        <div class="TitlebarLeft">
                            <h2>Crear o Editar Cuentas APP y WEB</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelEditarInfoAPP();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">

                                <div class="col-10" style="display: none">
                                    <asp:TextBox ID="txtCedualAntCuentaAPP" runat="server" Visible="False"></asp:TextBox>
                                    <asp:TextBox ID="txtCodigoProductoCuentasAPP" runat="server" Visible="False"></asp:TextBox>
                                    <asp:TextBox ID="txtNumCuentasAPP" runat="server" Visible="False"></asp:TextBox>
                                </div>

                                <div class="col-10 txt-align-left">
                                    <asp:Label ID="lblCrearEditarCuentasAPP" runat="server" CssClass="txt-big" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label32" runat="server" Text="Es Socio:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:RadioButtonList ID="rblEsSocioAPPWEB" AutoPostBack="true" CssClass="col-6 txt-small" RepeatDirection="Horizontal" TextAlign="Right" OnSelectedIndexChanged="rblEsSocioAPPWEB_SelectedIndexChanged" runat="server">
                                            <asp:ListItem Selected="True" Value="S">SI</asp:ListItem>
                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>

                                <div id="divCodigoSocio" runat="server" class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label45" runat="server" Text="Socio:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCodSocioAPPWEB" runat="server" CssClass="col-2" Font-Bold="true" onBlur="CargarDatosSocioAPPWEB()"></asp:TextBox>
                                        <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />
                                        <asp:FilteredTextBoxExtender ID="txtCodSocioAPPWEB_FilteredTextBoxExtender" runat="server" TargetControlID="txtCodSocioAPPWEB" FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                        <asp:ModalPopupExtender ID="btnBuscarSocio_ModalPopupExtender" runat="server"
                                            BackgroundCssClass="ModalPopupBG"
                                            CancelControlID="btnCanceli" OkControlID="btnOkayi"
                                            PopupControlID="Div1Socio" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                                            TargetControlID="Button2">
                                        </asp:ModalPopupExtender>
                                        <input id="Hiddeni" type="hidden" />

                                        <div style="display: none">
                                            <input id="btnOkayii" value="Done" type="button" />
                                            <input id="btnCancelii" value="Cancel" type="button" />
                                        </div>


                                        <asp:Button ID="Button2" runat="server" Text="Button" Style="display: none" />
                                        <asp:Button ID="btnBuscaDatosSocioAPPWEB" runat="server" Text="Button" Style="display: none" OnClick="btnBuscaDatosSocioAPPWEB_Click" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label33" runat="server" Text="Codigo Cédula:"></asp:Label>
                                    </div>
                                    <div class="col-2">
                                        <asp:DropDownList ID="ddlTipoCedula" runat="server" CssClass="col-9">
                                            <asp:ListItem Value="C">Cedula</asp:ListItem>
                                            <asp:ListItem Value="R">Ruc</asp:ListItem>
                                            <asp:ListItem Value="P">Pasaporte</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label ID="Label34" runat="server" Text="# Cédula:"></asp:Label>
                                    </div>

                                    <div class="col-3">
                                        <asp:TextBox ID="txtNumeroCedulaCtaAPP" runat="server" CssClass="col-10"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label35" runat="server" Text="Apellido Paterno:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtApellidoPatCtaAPP" runat="server" CssClass="col-6"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label36" runat="server" Text="Apellido Materno:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtApellidoMatCtaAPP" runat="server" CssClass="col-6"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label37" runat="server" Text="Nombres:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNombresCtaAPP" runat="server" CssClass="col-6"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label38" runat="server" Text="Lugar Dirección:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtLugarDireccionCtaAPP" Enabled="false" runat="server" CssClass="col-3"></asp:TextBox>
                                        <asp:TextBox ID="txtNombreLugarCtaAPP" runat="server" Enabled="false" CssClass="col-5"></asp:TextBox>
                                        <asp:Button ID="btnBuscaLugarNaci" runat="server" Text="..." OnClick="btnBuscaLugarNaci_Click" />
                                        <input id="hidCodL" type="hidden" />
                                        <input id="hidNomL" type="hidden" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label39" runat="server" Text="Calle Principal:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCallePrincipalCtaAPP" runat="server" CssClass="col-6"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label40" runat="server" Text="Número Casa:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtNumeroCasaCtaAPP" runat="server" CssClass="col-2"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label41" runat="server" Text="Calle Segundaria:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtCalleSecundariaCtaAPP" runat="server" CssClass="col-6"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label42" runat="server" Text="Sector:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtSectorCtaAPP" runat="server" CssClass="col-6"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label43" runat="server" Text="Celular:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtTelefonoCtaAPP" MaxLength="10" runat="server" CssClass="col-6"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label46" runat="server" Text="E-mail:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:TextBox ID="txtEmailAPPWEB" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label44" runat="server" Text="Sexo:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:RadioButtonList ID="rblSexoCtaAPP" runat="server" CssClass="col-6 txt-small" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="M" Selected="True">Masculino</asp:ListItem>
                                            <asp:ListItem Value="F">Femenino</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label55" runat="server" Text="Tipo Usuario:"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:Label ID="lblAuxTipoUsuario" runat="server" Style="display: none"></asp:Label>
                                        <asp:DropDownList ID="ddlTipoUsuario" CssClass="col-3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoUsuario_SelectedIndexChanged">
                                            <asp:ListItem Selected="True" Value="N">NORMAL</asp:ListItem>
                                            <asp:ListItem Value="A">ADMINISTRADOR</asp:ListItem>
                                            <asp:ListItem Value="C">CONSULTAS</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div id="divEstado" runat="server" class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label56" runat="server" Text="Estado"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:DropDownList ID="ddlEstadoUsuWeb" CssClass="col-3" runat="server">
                                            <asp:ListItem Selected="True" Value="N">NORMAL</asp:ListItem>
                                            <asp:ListItem Value="R">RESTRINGIDO</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div id="divUsuarioClave" runat="server" class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label53" runat="server" Text="Usuario"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtUsuarioWebEnmascarado" runat="server" Enabled="false" CssClass="col-9"></asp:TextBox>
                                        <asp:TextBox ID="txtUsuarioWeb" runat="server" Enabled="false" CssClass="col-9" Visible="false"></asp:TextBox>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="Label54" runat="server" Text="Clave"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtClaveWeb" runat="server" Enabled="false" CssClass="col-9"></asp:TextBox>
                                        <asp:TextBox ID="txtClaveWebAux" runat="server" Enabled="false" Visible="false" CssClass="col-9"></asp:TextBox>
                                    </div>
                                    <div class="col-3">
                                        <asp:LinkButton ID="lnkBtnGenerarClave" runat="server" OnClick="lnkBtnGenerarClave_Click">Generar</asp:LinkButton>
                                    </div>
                                </div>

                                <div id="divOlvidoUsuario" runat="server" class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:LinkButton ID="lnkBtnOlvidoUsuario" runat="server" OnClick="lnkBtnOlvidoUsuario_Click">Olvido de Usuario</asp:LinkButton>
                                    </div>
                                    <div class="col-3">
                                    </div>
                                    <div class="col-3">
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <input id="btnOkay3APP" style="display: none;" value="Aceptar" type="button" class="col-10" />
                                        <asp:Button ID="btnGuardarCtaAPPWEB" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarCtaAPPWEB_Click" />
                                    </div>
                                    <div class="col-2 caja" id="divbtnNuevaCuenta" runat="server">
                                        <asp:Button ID="btnNuevCtaAPPWEB" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevCtaAPPWEB_Click" />
                                    </div>
                                    <div class="col-2 caja" style="display: none">
                                        <input id="btnCancel3APP" value="Cancelar" type="button" class="col-10 bg-high-blue" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <asp:Label ID="lblMensajeErrorCtaAPP" runat="server" ForeColor="Red" Style="font-size: x-large; font-weight: 700; font-family: 'Times New Roman', Times, serif"></asp:Label>
                                </div>
                            </div>
                            <div class="col-5 caja">

                                <h2>DATOS REGISTRO CIVIL</h2>

                                <div class="col-10 flex flex-wrap flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label83" runat="server" Text="Cédula/RUC:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCedualRucRC" runat="server" CssClass="col-5"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label86" runat="server" Text="Código Dactilar: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:CheckBox ID="chkCodigoDactilar" AutoPostBack="true" OnCheckedChanged="chkCodigoDactilar_CheckedChanged" runat="server" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoDactilarRC" runat="server"></asp:TextBox>
                                    </div>
                                </div>


                                <div class="col-10">
                                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-7 caja">
                                            <asp:Image ID="ImgFotoFirma" runat="server" Style="width: 90%" />
                                        </div>
                                        <div class="col-3 caja">
                                            <asp:Image ID="ImgFotoSocio" runat="server" Style="width: 90%" />
                                        </div>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-4 caja">
                                        <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="col-10" OnClick="btnConsultar_Click" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <asp:Label ID="lblMensajeRC" runat="server"></asp:Label>
                                </div>
                                <div class="caja-1">
                                    <asp:Label ID="lblMensajeRegCivil" runat="server"></asp:Label>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" runat="server"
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

            <div id="Div1Socio" style="display: none;">
                <iframe id="Iframe4" frameborder="0" src="ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <div style="display: none">
                <asp:Label ID ="lblUrlSendMail" runat="server"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimirContarato" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

