<%@ Page Language="C#" Title="Ingreso de Información de Posibles Socios" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SociosNoAceptados.aspx.cs" Inherits="Mantenimiento_SociosNoAceptados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            tablaFija();
            clickFileUploadButton();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function clickFileUploadButton() {
            //$('#<%=btnSubirFoto.ClientID %>').click(function () {                
            //    $('#<%=FileUpload1.ClientID %>').click();
            //    previewFile();
            //});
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

        /*
        Modal Busqueda en Pestana de gestion
        */
        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }

        function CancelarLN() {
        }

        function CargarDatos() {
            if (document.getElementById('<%=txtSocio.ClientID %>').value != '')
                __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtSocio.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
                    __doPostBack("<%= Button1.UniqueID %>", "");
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
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox3" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap">
                <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Style="min-height: calc(100% - 30px); height: auto; overflow: hidden;"
                    Width="100%" CssClass="tabs flex flex-wrap col-10">

                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="INGRESO">
                        <ContentTemplate>
                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="Label1" runat="server" Text="Ingreso de Información de Posibles Socios" CssClass="txt-medium" Font-Bold="True" ForeColor="#000066"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap">
                                <div class="col-6 caja">
                                    <div class="col-10 flex flex-wrap flex-just-s-around">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label8" runat="server" Text="Ingreso de Información" ForeColor="#000066" Font-Bold="True" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-4" style="margin-top: 5px;">
                                            <div class="col-7">
                                                <asp:DropDownList ID="ddlFiltroBusqueda" runat="server" OnSelectedIndexChanged="ddlFiltroBusqueda_SelectedIndexChanged" CssClass="col-8" AutoPostBack="True">
                                                    <asp:ListItem Value="1">CEDULA</asp:ListItem>
                                                    <asp:ListItem Value="2">NOMBRES</asp:ListItem>
                                                    <asp:ListItem Value="3">PASAPORTE</asp:ListItem>
                                                    <asp:ListItem Value="4">RUC</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Label ID="Label24" runat="server" Text="Filtro de Búsqueda" CssClass="txt-small" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                            </div>

                                            <div class="col-4">
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="lblCedula" runat="server" Text="Cédula:"></asp:Label>
                                                    <asp:Label ID="lblPasaporte" runat="server" Text="Pasaporte:" Visible="false"></asp:Label>
                                                    <asp:Label ID="lblNombre" runat="server" CssClass="txt-small" Text="Socio :" Visible="false"></asp:Label>
                                                    <asp:Label ID="lblRuc" runat="server" Text="RUC:" Visible="false"></asp:Label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox ID="txtId" runat="server" AutoPostBack="true" OnTextChanged="txtId_TextChanged" CssClass="col-8"></asp:TextBox>
                                                    <asp:TextBox ID="txtIdFiltroNombre" runat="server" AutoPostBack="true" OnTextChanged="txtIdFiltroNombre_TextChanged" CssClass="col-8" Visible="false"></asp:TextBox>
                                                    <asp:TextBox ID="txtSocio" runat="server" TabIndex="5" OnBlur="CargarDatos()" CssClass="col-1" Style="display: none"></asp:TextBox>
                                                    <asp:Button ID="lnkSocio" CssClass="botonesAbrePopUp" Text="..." runat="server" Style="display: none" />
                                                    <asp:TextBox ID="txtPasaporte" runat="server" AutoPostBack="true" OnTextChanged="txtPasaporte_TextChanged" CssClass="col-8" Visible="false"></asp:TextBox>
                                                    <asp:TextBox ID="txtRuc" runat="server" AutoPostBack="true" OnTextChanged="txtRuc_TextChanged" CssClass="col-8" Visible="false"></asp:TextBox>
                                                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                                        CancelControlID="btnCancel" OkControlID="btnOkay" TargetControlID="lnkSocio"
                                                        PopupControlID="Panel22" Drag="true" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();">
                                                    </asp:ModalPopupExtender>
                                                    <input id="Hidden1" type="hidden" />
                                                </div>

                                                <div class="col-2">
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                        <asp:Label ID="Label11" CssClass="col-10" runat="server" Text="Socio:"></asp:Label>
                                                        <div class="col-10">
                                                            <asp:RadioButton ID="rbSocioSI" Text="SI" GroupName="Socio" Enabled="false" runat="server" />
                                                            <asp:RadioButton ID="rbSocioNO" Text="NO" GroupName="Socio" Enabled="false" runat="server" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="lblNombEmpresa" Visible="false" runat="server" Text="Empresa:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtNombEmpresa" Visible="false" runat="server" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label3" runat="server" Text="Apellidos:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtApellidos" Enabled="false" runat="server" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label4" runat="server" Text="Nombres:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtNombres" Enabled="false" runat="server" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label6" runat="server" Text="Teléfono:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtTelefono" runat="server" CssClass="col-4" AutoPostBack="True" OnTextChanged="txtTelefono_TextChanged"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label12" runat="server" Text="Direccion:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtDireccion" runat="server" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-10">
                                                    <asp:Label ID="Label5" runat="server" Text="Observaciones" CssClass="col-10"></asp:Label>
                                                    <asp:TextBox ID="txtObservaciones" runat="server" Height="80px" MaxLength="250" TextMode="MultiLine" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-just-center flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-4 caja">
                                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="False" CssClass="col-10 bg-high-blue" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-3 flex flex-wrap flex-just-center" style="margin-top: 5px;">
                                            <asp:Image ID="ImgFoto" runat="server" Width="120px" Height="200px" />
                                            <a href="#" id="btnSubirFoto" class="col-10" runat="server" visible="false">Subir Foto</a>
                                            <asp:FileUpload ID="FileUpload1" runat="server" onchange="previewFile(this)" CssClass="col-10" Style="max-height: 25px;" />
                                        </div>
                                    </div>
                                </div>
                                <div style="display: none">
                                    <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="lblUsrAsignado" runat="server" Visible="False"></asp:Label>
                                    <asp:Label ID="lblUsuNombre" runat="server" Visible="False"></asp:Label>

                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="CONSULTA">
                        <ContentTemplate>
                            <div class="col-7 caja">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label9" runat="server" Text="Busqueda" ForeColor="#000066" Font-Bold="True" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label10" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                            <br />
                                            <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" AutoPostBack="True" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                                <asp:ListItem Selected="True" Value="USU">Por Usuario:</asp:ListItem>
                                                <asp:ListItem Value="TO">Por Tipo Operacion:</asp:ListItem>
                                                <asp:ListItem Value="ID">Por Identificación:</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="lblEtiquetaNomID" runat="server"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtNombreId" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-4 flex flex-wrap">
                                            <div class="col-5">
                                                <asp:Label ID="lblEtiTipoOperacion" runat="server" Text="Tipo Operacion:"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlTipoOperacion" runat="server" CssClass="col-6" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoOperacion_SelectedIndexChanged">
                                                    <asp:ListItem Value="CREDITO">CREDITO</asp:ListItem>
                                                    <asp:ListItem Value="INVERSION">INVERSION</asp:ListItem>
                                                    <asp:ListItem Value="TCREDITO">TARJETA DE CREDITO</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-5">
                                                <asp:Label ID="lblEtiUsuario" runat="server" Text="Usuario:"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlUsuario" runat="server" CssClass="col-6" AutoPostBack="True" OnSelectedIndexChanged="ddlUsuario_SelectedIndexChanged"></asp:DropDownList>    
                                            </div>                                                                                    
                                        </div>                                        
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                                        </div>
                                    </div>
                                    <div style="margin-top: 5px">
                                        <asp:Panel ID="Panel1" ScrollBars="Vertical" Height="300px" CssClass="tablaFija" runat="server">
                                            <asp:GridView ID="grdSociosNoAceptados" runat="server" Width="100%" CssClass="table" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdSociosNoAceptados_RowCommand" OnRowCreated="grdSociosNoAceptados_RowCreated">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodIDGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUM_IDENTIFICACION")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nombres">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombresGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblObservacionesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodSucursalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SUCURSAL")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Sucursal">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNomSucursalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion_sucursal")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Usuario">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombres_usuario")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Ingreso">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaIngresoGRD" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Telefono">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTelefonoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TELEFONO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tipo Operación">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoOperacionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_OPERACION")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="eliminar" Text="ELIMINAR" Visible="False">
                                                        <ItemStyle ForeColor="Red" />

                                                    </asp:ButtonField>

                                                </Columns>
                                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="GESTIONES">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap">
                                <!--cabecera-->
                                <div class="col-3 caja">
                                    <div class="col-10 flex flex-wrap flex-just-s-around">
                                        <div class="col-10" style="margin-top: 5px;">
                                            <asp:Label ID="Label17" runat="server" Text="Num. Gestion:" CssClass="col-3"></asp:Label>
                                            <asp:TextBox ID="txtNumGestion" runat="server" CssClass="col-5" Enabled="False"></asp:TextBox>
                                        </div>
                                        <div class="col-10" style="margin-top: 5px;">
                                            <asp:Label ID="Label20" runat="server" Text="Tipo Gestion:" CssClass="col-3"></asp:Label>
                                            <asp:DropDownList ID="ddlTipoGestion" runat="server" CssClass="col-5">
                                                <asp:ListItem Value="PRESENCIAL">PRESENCIAL</asp:ListItem>
                                                <asp:ListItem Value="TELEFONICA">TELEFONICA</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-10 flex flex-wrap flex-just-s-around">
                                        <div class="col-10" style="margin-top: 5px;">
                                            <asp:Label ID="Label18" runat="server" Text="Persona/Socio:" CssClass="col-3"></asp:Label>
                                            <asp:TextBox ID="txtPersonaSocio" runat="server" CssClass="col-5" Enabled="False"></asp:TextBox>
                                            <asp:Label ID="lblGSTNumIdentificacion" runat="server" Visible="False"></asp:Label>
                                            <asp:Button ID="btnBuscarSocioGestion" runat="server" Text="..." OnClick="btnBuscarSocioGestion_Click" CssClass="col-1" />
                                            <asp:ModalPopupExtender ID="ModalPopupExtender7"
                                                runat="server"
                                                BackgroundCssClass="ModalPopupBG"
                                                CancelControlID="btnCancelLC"
                                                OkControlID="btnOkLN"
                                                OnCancelScript="CancelarLN();"
                                                PopupControlID="pnlBusquedaPosibleSocio"
                                                TargetControlID="btnBuscarSocioGestion" DynamicServicePath="" Enabled="True">
                                            </asp:ModalPopupExtender>
                                            <div class="popup_Buttons" style="display: none">
                                                <input id="btnOkLN" type="button" value="Done" />
                                                <input id="btnCancelLN" type="button" value="Cancel" />
                                            </div>
                                        </div>
                                        <div class="col-10" style="margin-top: 5px;">
                                            <asp:Label ID="Label21" runat="server" Text="Tipo Operacion:" CssClass="col-3"></asp:Label>
                                            <asp:DropDownList ID="ddlTipoOperacionGestion" runat="server" AutoPostBack="True" CssClass="col-5" OnSelectedIndexChanged="ddlTipoOperacionGestion_SelectedIndexChanged">
                                                <asp:ListItem Value="CREDITO">CREDITO</asp:ListItem>
                                                <asp:ListItem Value="INVERSION">INVERSION</asp:ListItem>
                                                <asp:ListItem Value="TCREDITO">TARJETA DE CREDITO</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-10 flex flex-wrap flex-just-s-around">
                                        <div class="col-10" style="margin-top: 5px;">
                                            <asp:Label ID="Label19" runat="server" Text="Fecha Gestion:" CssClass="col-3"></asp:Label>
                                            <asp:TextBox ID="txtFechaGestion" runat="server" CssClass="col-4" Font-Bold="False" Enabled="false"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskedEditExtender30" runat="server" TargetControlID="txtFechaGestion" Mask="99/99/9999" MaskType="Date"
                                                InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                            <asp:ImageButton ID="ImageButton30" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                            <asp:CalendarExtender ID="CalendarExtender30" PopupButtonID="ImageButton30" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaGestion" Enabled="false" />
                                        </div>
                                    </div>

                                    <div id="divFechaTentativa" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-10" style="margin-top: 15px;">
                                            <asp:Label ID="Label16" runat="server" Text="Fecha Tentativa:"></asp:Label>
                                            <asp:TextBox ID="txtFechaNegociacion" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                                            <asp:MaskedEditExtender
                                                ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaNegociacion" Mask="99/99/9999" MaskType="Date"
                                                InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                            <asp:ImageButton ID="ibTxtFechaNegociacion" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                                            <asp:CalendarExtender ID="ceTxtFechaNegociacion" PopupButtonID="ibTxtFechaNegociacion" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaNegociacion" Enabled="True" />

                                        </div>
                                    </div>

                                    <div id="divCapital" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label13" runat="server" Text="Capital:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtCapital" runat="server" CssClass="col-5"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" TargetControlID="txtCapital"
                                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCapital" Enabled="True">
                                            </asp:FilteredTextBoxExtender>
                                            <asp:RequiredFieldValidator
                                                ID="RequiredFieldValidator63"
                                                runat="server"
                                                Text="*"
                                                ForeColor="Red"
                                                ErrorMessage="Capital es requerido..."
                                                ControlToValidate="txtCapital"
                                                ValidationGroup="."
                                                SetFocusOnError="True"
                                                Display="None" />
                                            <asp:ValidatorCalloutExtender
                                                ID="ValidatorCalloutExtender63"
                                                runat="server"
                                                BehaviorID="RequiredFieldValidator63_ValidatorCalloutExtender"
                                                TargetControlID="RequiredFieldValidator63" Enabled="True">
                                            </asp:ValidatorCalloutExtender>
                                        </div>
                                    </div>

                                    <div id="divPlazo" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label14" runat="server" Text="Plazo(dias):"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtPlazoDias" runat="server" AutoPostBack="True" CssClass="col-5" OnTextChanged="txtPlazoDias_TextChanged"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtPlazoDias"
                                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtPlazoDias" Enabled="True">
                                            </asp:FilteredTextBoxExtender>
                                            <asp:RequiredFieldValidator
                                                ID="RequiredFieldValidator1"
                                                runat="server"
                                                Text="*"
                                                ForeColor="Red"
                                                ErrorMessage="Plazo es requerido..."
                                                ControlToValidate="txtPlazoDias"
                                                ValidationGroup="."
                                                SetFocusOnError="True"
                                                Display="None" />
                                            <asp:ValidatorCalloutExtender
                                                ID="ValidatorCalloutExtender1"
                                                runat="server"
                                                BehaviorID="RequiredFieldValidator64_ValidatorCalloutExtender"
                                                TargetControlID="RequiredFieldValidator1" Enabled="True">
                                            </asp:ValidatorCalloutExtender>
                                        </div>
                                    </div>

                                    <div id="divTasa" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label15" runat="server" Text="Tasa:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtTasa" runat="server" CssClass="col-5"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtTasa"
                                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtTasa" Enabled="True">
                                            </asp:FilteredTextBoxExtender>
                                            <asp:RequiredFieldValidator
                                                ID="RequiredFieldValidator2"
                                                runat="server"
                                                Text="*"
                                                ForeColor="Red"
                                                ErrorMessage="Tasa es requerido..."
                                                ControlToValidate="txtTasa"
                                                ValidationGroup="."
                                                SetFocusOnError="True"
                                                Display="None" />
                                            <asp:ValidatorCalloutExtender
                                                ID="ValidatorCalloutExtender2"
                                                runat="server"
                                                BehaviorID="RequiredFieldValidator2_ValidatorCalloutExtender"
                                                TargetControlID="RequiredFieldValidator2" Enabled="True">
                                            </asp:ValidatorCalloutExtender>
                                        </div>
                                    </div>

                                    <div class="col-10" style="margin-top: 5px;">
                                        <asp:Label ID="Label22" runat="server" Text="Observacion:" CssClass="col-3"></asp:Label>
                                        <asp:TextBox ID="txtObservacionGestion" runat="server" CssClass="col-7" Rows="4" TextMode="MultiLine"></asp:TextBox>
                                    </div>


                                    <div class="col-10 flex flex-wrap flex-just-s-around">
                                        <div class="col-4 caja flex flex-wrap flex-just-center">
                                            <asp:Button ID="btnGrabarGestion" OnClick="btnGrabarGestion_Click" runat="server" Text="Grabar" />
                                        </div>
                                    </div>
                                </div> 

                                <!--detalle-->
                                <div class="col-6 caja" style="margin-left: 10px;">
                                    <asp:Panel ID="Panel2" ScrollBars="Vertical" Height="300px" CssClass="tablaFija" runat="server">
                                        <asp:GridView ID="grdGestiones" runat="server" Width="100%" CssClass="table" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." 
                                            OnRowCommand="grdGestiones_RowCommand" >
                                            <Columns>
                                                <asp:TemplateField HeaderText="Num. Gestion">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumGestion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUM_GESTION")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Num. Id" Visible="False">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumIdGestion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUM_IDENTIFICACION")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Usuario Gestion">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblUsuarioGestion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USUARIO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Gestion">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaGestion" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_GESTION")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tipo Gestion">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipoGestion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_GESTION")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tipo Operacion" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipoOperacionGestion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_OPERACION")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Estado">
                                                    <ItemTemplate>
                                                        <asp:DropDownList ID="ddlEstadoGestion" runat="server">
                                                            <asp:ListItem Value="P">PENDIENTE</asp:ListItem>
                                                            <asp:ListItem Value="C">CERRADO</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacinoesGestion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACION")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="fechaTentativa" Visible="false">
                                                    <ItemTemplate>                                       
                                                        <asp:Label ID="lblFechaTentativa" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_TENTATIVA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Capital" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCapital" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CAPITAL")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Plazo" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPlazo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PLAZO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="tasa" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTasa" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TASA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:ButtonField CommandName="grabar" Text="Grabar estado">
                                                    <ItemStyle ForeColor="Blue" />
                                                </asp:ButtonField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                    <ControlStyle ForeColor="#000099" />
                                                </asp:ButtonField>

                                            </Columns>
                                            <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>

                            <asp:Panel ID="pnlBusquedaPosibleSocio" runat="server" CssClass="modal">
                                <div class="modal-container col-8">
                                    <div class="modal-header">
                                        <h2>Busqueda</h2>
                                        <div class="TitlebarRight" onclick="cancel1();">
                                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                                        </div>                                    
                                    </div>
                                    <div class="modal-content">
                                        <div class="col-10 flex flex-wrap flex-just-s-around" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label23" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                                <br />
                                                <asp:RadioButtonList ID="rbGSTTipoBusquedaSocio" CssClass="txt-small" runat="server">
                                                    <asp:ListItem Selected="True" Value="NOM">Por Nombre:</asp:ListItem>
                                                    <asp:ListItem Value="ID">Por Identificación:</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-2">
                                                <asp:TextBox ID="txtGSTNombreId" CssClass="col-9" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnGSTBuscar" runat="server" Text="Buscar" CssClass="bg-high-blue col-10" OnClick="btnGSTBuscar_Click" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="False" />
                                            </div>
                                        </div>
                                        <div style="margin-top: 5px">
                                            <asp:Panel ID="Panel3" ScrollBars="Vertical" Height="300px" CssClass="tablaFija" runat="server">
                                                <asp:GridView ID="grdGSTBusqueda" runat="server" Width="100%" CssClass="table" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdGSTBusqueda_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="ID">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodIDGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUM_IDENTIFICACION")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Nombres">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNombresGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRES")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Observaciones">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblObservacionesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodSucursalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SUCURSAL")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Sucursal">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNomSucursalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion_sucursal")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Usuario">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNombreUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombres_usuario")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha Ingreso">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblFechaIngresoGRD" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Telefono">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTelefonoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TELEFONO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Tipo Operación">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTipoOperacionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_OPERACION")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:ButtonField CommandName="seleccionar" Text="SELECCIONAR">
                                                            <ItemStyle ForeColor="Blue" />
                                                        </asp:ButtonField>

                                                    </Columns>
                                                    <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                        <div class="col-10" style="display: none">
                                            <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                                        </div>
                                    </div>
                                </div>                                
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="TRANSACCION GESTIONES" >
                        <ContentTemplate>
                            <div class="col-10 caja">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label2" runat="server" Text="Busqueda" ForeColor="#000066" Font-Bold="True" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label25" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                            <br />
                                            <asp:RadioButtonList ID="rbGSTTipoBuscaGestion" CssClass="txt-small" AutoPostBack="True" OnSelectedIndexChanged="rbGSTTipoBuscaGestion_SelectedIndexChanged" runat="server">
                                                <asp:ListItem Selected="True" Value="USU">Por Usuario:</asp:ListItem>
                                                <asp:ListItem Value="TO">Por Tipo Operacion:</asp:ListItem>
                                                <asp:ListItem Value="ID">Por Identificación:</asp:ListItem>
                                                <asp:ListItem Value="FE">Por Fecha:</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="lblIdTransGestion" runat="server" Text="Identificacion"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtIdTransGestion" CssClass="col-9" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-4 flex flex-wrap">
                                            <div class="col-5">
                                                <asp:Label ID="Label27" runat="server" Text="Tipo Operacion:"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlTipoOpTransGestion" runat="server" CssClass="col-6" AutoPostBack="True">
                                                    <asp:ListItem Value="CREDITO">CREDITO</asp:ListItem>
                                                    <asp:ListItem Value="INVERSION">INVERSION</asp:ListItem>
                                                    <asp:ListItem Value="TCREDITO">TARJETA DE CREDITO</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-5">
                                                <asp:Label ID="Label28" runat="server" Text="Usuario:"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlUsrTransGestiones" runat="server" CssClass="col-6" AutoPostBack="True" ></asp:DropDownList>    
                                            </div>                                                                                    
                                        </div>
                                        <div class="col-4 flex flex-wrap" >
                                            <asp:Label ID="lblEtiFecIni" runat="server" Text="FECHA INICIAL: "></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFechaFactInicio" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px" Visible="false"></asp:TextBox>
                                            <asp:CalendarExtender ID="txtFechaFactInicio_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image3" TargetControlID="txtFechaFactInicio" >
                                            </asp:CalendarExtender>
                                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" Visible="false" />
                                        </div>

                                        <div class="col-4 flex flex-wrap">
                                            <asp:Label ID="lblEtiFecFin" runat="server" Text="FECHA FINAL: "></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtFechaFactFinal" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px" AutoPostBack="True" Visible="false"></asp:TextBox>
                                            <asp:CalendarExtender ID="txtFechaFactFinal_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaFactFinal">
                                            </asp:CalendarExtender>
                                            <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" Visible="false" />
                                        </div>

                                        <div class="col-2 caja">
                                            <asp:Button ID="cmdBuscaTransGestion" runat="server" Text="Buscar" CssClass="col-10" OnClick="cmdBuscaTransGestion_Click" />
                                        </div>
                                    </div>
                                    <div style="margin-top: 5px">
                                        <asp:Panel ID="Panel4" ScrollBars="Vertical" Height="300px" CssClass="tablaFija" runat="server">
                                            <div class="col-10 txt-align-left" style="margin-top: 5px">
                                                <asp:CheckBox ID="chkTodasOpciones" runat="server" AutoPostBack="True" CssClass="txt-small" OnCheckedChanged="chkTodasOpciones_CheckedChanged" Text=" Seleccionar Todas" />
                                            </div>
                                            <asp:GridView ID="grdTransacGestiones" runat="server" Width="100%" CssClass="table" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdTransacGestiones_RowCommand" OnRowCreated="grdSociosNoAceptados_RowCreated"
                                                OnRowDataBound="grdTransacGestiones_RowDataBound">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkSelec"
                                                                runat="server" AutoPostBack="true" />
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodIDGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUM_IDENTIFICACION")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="TIPO_ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoID" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_IDENTIFICACION")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nombres">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombresGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tipo Gestión">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoOperacionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_OPERACION")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Oficial Gestión">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "oficial_gestion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Ingreso Gestión">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaIngresoGRD" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "fecha_gestion")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Fecha Vencimiento">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaVencimiento" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "fecha_vencimiento")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tasa">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTasa" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TASA")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Sucursal">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNomSucursalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion_sucursal")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> ' Visible="true"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumGesion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUM_GESTION")%> ' ></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstdo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> ' ></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="REEMPLAZO">
                                                        <ItemTemplate>
                                                            <asp:DropDownList ID="ddlEmpleados" AppendDataBoundItems="true" runat="server" AutoPostBack="True">
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

<%--                                                    <asp:TemplateField HeaderText="Cod.Empl. Reemplazo" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoEmpleadoReemplazo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPLEADO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>--%>
                                                    <asp:ButtonField CommandName="eliminar" Text="ELIMINAR" Visible="False">
                                                        <ItemStyle ForeColor="Red" />
                                                    </asp:ButtonField>
                                                </Columns>
                                                <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                            </asp:GridView>
                                        </asp:Panel>

                                        <div class="col-10 flex flex-just-center">
                                            <div class="col-2 caja">
                                                <asp:Button ID="cmbGuarda" runat="server" CssClass="col-10" Text="ACTUALIZAR" OnClick="cmbGuarda_Click" />
                                            </div>
                                        </div>

                                    </div>
                                </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                </asp:TabContainer>
            </div>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>
            <div id="Panel22" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=1&producto=1&moneda=1&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:Button ID="Button1" runat="server"  Text="Button" OnClick="Button1_Click" Style="display: none; height: 26px" />
            


        </ContentTemplate>

    </asp:UpdatePanel>            
</asp:Content>
