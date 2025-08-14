<%@ Page Language="C#" Title="Instituciones Billetera" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="MantenimientoInsBilletera.aspx.cs" Inherits="Mantenimiento_MantenimientoInsBilletera" UICulture="es" Culture="es-MX" Async="true"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script async defer src="https://maps.googleapis.com/maps/api/js?key=AIzaSyAhc-1c0OHQjxzGKV3y1-CRTEV3JGI5W0I&libraries=places&language=es"></script>

    <script type="text/javascript">

        function CargarDatos() {
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtSocio.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function cancelB() {
            window.parent.document.getElementById('btnCancelpnl').click();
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

        function previewFileD1() {
            console.log("Imagen cargada");
            var preview = document.querySelector('#<%=ImageLogo.ClientID %>');

            var file = document.querySelector('#<%=FileUpload1.ClientID %>').files[0];

            var reader = new FileReader();

            reader.onloadend = function () {
                document.getElementById('<%=lblLogoHdn.ClientID%>').tex = reader.result;
                preview.src = document.getElementById('<%=lblLogoHdn.ClientID%>').textContent;
            }

            if (file) {
                reader.readAsDataURL(file);
            } else {
                document.getElementById('<%=lblLogoHdn.ClientID%>').textContent = "";
            }
        }

        function solonumeros(e) {

            var key;

            if (window.event) // IE
            {
                key = e.keyCode;
            }
            else if (e.which) // Netscape/Firefox/Opera
            {
                key = e.which;
            }

            if (key < 48 || key > 57) {
                return false;
            }

            return true;
        }

        function sololetras(e) {

            var key;

            if (window.event) // IE
            {
                key = e.keyCode;
            }
            else if (e.which) // Netscape/Firefox/Opera
            {
                key = e.which;
            }

            if (key >= 48 && key <= 57) {
                return false;
            }

            return true;
        }

        function Cancelar1() {

        }

        //Mapa
        var mapcode;
        var diag;

        function getLocation() {
            if (navigator.geolocation) {
                console.log("Generando posicion");
                navigator.geolocation.getCurrentPosition(showPosition);
            } else {
                alert("Geolocation is not supported by this browser.");
            }
        }

        function showPosition(position) {
            //mapcode = new google.maps.Geocoder();
            document.querySelector('#map_populate').style.display = 'block';
            document.getElementById('<%=hLatitud.ClientID %>').value = position.coords.latitude;
            document.getElementById('<%=hLongitud.ClientID %>').value = position.coords.longitude;

            document.getElementById('<%=txtLatitud.ClientID %>').value = window.parent.document.getElementById('<%=hLatitud.ClientID %>').value
            document.getElementById('<%=txtLongitud.ClientID %>').value = window.parent.document.getElementById('<%=hLongitud.ClientID %>').value

            var lnt = new google.maps.LatLng(position.coords.latitude, position.coords.longitude);

            var diagChoice = {
                zoom: 19,
                center: lnt,
                diagId: google.maps.MapTypeId.ROADMAP
            }
            diag = new google.maps.Map(document.getElementById('map_populate'), diagChoice);

            google.maps.event.addListener(diag, 'click', function (event) {
                var latlng = event.latLng;
                document.getElementById('<%=hLatitud.ClientID %>').value = latlng.lat();
                document.getElementById('<%=hLongitud.ClientID %>').value = latlng.lng();

                document.getElementById('<%=txtLatitud.ClientID %>').value = window.parent.document.getElementById('<%=hLatitud.ClientID %>').value
                document.getElementById('<%=txtLongitud.ClientID %>').value = window.parent.document.getElementById('<%=hLongitud.ClientID %>').value
            });
        }

        function marcarUbicacion(latitud, longitud) {
            var lnt = new google.maps.LatLng(latitud, longitud);
            document.querySelector('#map_populate').style.display = 'block';
            var diagChoice = {
                zoom: 19,
                center: lnt,
                diagId: google.maps.MapTypeId.ROADMAP
            }
            diag = new google.maps.Map(document.getElementById('map_populate'), diagChoice);
            getLocation();
        }


        function cancelCG() {
            window.parent.document.getElementById('btnCancelCG').click();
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
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" /> 
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <asp:HiddenField ID="hdnValidar" runat="server" />
            <!-- Pantalla Buscador -->
            <div class="col-10 caja">
                <div class="col-10  flex flex-wrap flex-align-items-center">
                    <div class="col-2">
                        <asp:Label ID="Label2" runat="server" Text="Tipo de Búsqueda" Font-Bold></asp:Label>
                        <br/>
                        <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" CssClass="txt-small">
                            <asp:ListItem Value="T" Selected="True">Todos</asp:ListItem>
                            <asp:ListItem Value="ID">Por Identificación</asp:ListItem>
                            <asp:ListItem Value="NOM">Por Nombre Ins.</asp:ListItem>
                            <asp:ListItem Value="ESTAB">Establecimiento</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>

                    <div class="col-1">
                        <asp:Label ID="Label12" runat="server" Text="Filtro: "></asp:Label>
                    </div>

                    <div class="col-2">
                        <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                    </div>

                    <div class="col-1 caja">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                    </div>

                    <div class="col-1 caja">
                        <asp:Button ID="Button2" runat="server" Text="Exportar" CssClass="col-10" OnClick="btnExportar_Click" />
                    </div>

                    <div class="col-1"></div>
                    <div class="col-2">
                        <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevo_Click" />
                    </div>
                </div>

                <div class="col-10 " ID="div_table_inst" Visible="false" runat="server">
                    <asp:Label ID="lblRowANT" runat="server" Text="0" Visible="false"></asp:Label>
                    <div class="col-10 tablaFija" style="overflow-y: scroll; height: 280px" runat="server" id="div_table_inst_scroll">
                        <asp:GridView ID="grdInstitucionesBilletera" CssClass="table" AutoGenerateColumns="false" Width="100%" EmptyDataText="No se ha encontrado ninguna Institución..."
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" runat="server" OnRowCommand="grdInstitucionesBilletera_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Código">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_INSTITUCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

								<asp:TemplateField HeaderText="Establecimiento">
									<ItemTemplate>
										<asp:Label ID="lblNombreEstablecimiento" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_ESTABLECIMIENTO")%> '></asp:Label>
									</ItemTemplate>
								</asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SOCIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_INSTITUCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C.I/RUC">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCedulaRucResponsableGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CEDULA_RUC_RESPONSABLE")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Clave" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblClaveGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CLAVE_INSTITUCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Vig.Ini">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaVigIniGRDINSBILL" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_VIGINCIA_INCIAL")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Vig.Fin">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaVigFinGRDINSBILL" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_VIGENCIA_FINAL")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Contacto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblResponsableGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "RESONSABLE_INSITUTICION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacionesGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="#Cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuenNumeroCuentaGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Canal">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoCanal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_CANAL")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Código Prod." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoProductoGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Clave" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblClaveResultadoGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Resultado_passw")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                
                                <asp:TemplateField HeaderText="Dir" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDireccioninstitucion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cbs_direccion")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="correo" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCorreo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cbs_correoS")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="NroComercio" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNroComercio" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NRO_COMERCIO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Telf" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTelfInstitucion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CBS_telefono")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cat" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCategoriaServ" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "id_categoria_serv")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Beneficios" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBeneficiosInst" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "beneficios")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Prov" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblProvincia" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "id_provincia")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Ciudad" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCiudad" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "id_ciudad")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="url" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUrl" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "link_url")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="redes" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRedes" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "redes")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="imagenInst" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblImgInst" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "imagen_logo64")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                

                                <asp:TemplateField HeaderText="codSucursalP" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSucursalPrincipal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CBS_CODIGO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="actPrincipal" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblActividadPrincipal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ACT_PRINCIPAL")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="rucActivo" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRucactivo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIENE_RUC_ACTIVO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="actEconomica" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblActividadEco" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ACTIVIDAD_ECONOMICA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="desActPrincipal" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesActividadPrincipal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESC_ACTIVIDAD")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="latitudSucP" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLatP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CBS_LATITUD")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="LongitudSucP" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLonP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CBS_LONGITUD")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nom_Resp" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreRep" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nom_rep")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Ced_Resp" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCedulaRep" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ced_resp")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Red_Facebook" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRedFacebook" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "URL_FACEBOOK")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Red_Tiktok" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRedtiktok" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "URL_TIKTOK")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Red_Twitter" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRedTwitter" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "URL_TWITTER")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Red_Instagram" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRedInstagram" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "URL_INSTRAGRAM")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                

                                <asp:TemplateField HeaderText="Red_Youtube" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRedYoutube" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "URL_YOUTUBE")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="CANAL" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCanal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CANAL_GEN")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="DiasAtencion" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDiasAtencion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DIAS_ATENCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="HorarioAtencion" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHorarioAtencion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "HORARIO_ATENCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ColocacionQr" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblColocacionQr" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COLOCADO_QR")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ColocacionRompe" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblColocacionRompe" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ROMPETRAFICO_COLOCADO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="FechaColocacion" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblColocacionFecha" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_COLOCACION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
								
								<asp:TemplateField HeaderText="NombreRepLegal" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreRepLegal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOM_REP")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
								
								<asp:TemplateField HeaderText="CedulaRepLegal" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCedulaRepLegal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CED_RESP")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
								<asp:TemplateField HeaderText="Modificado" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblModificado" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MODIFICADO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="actPrincipalBilletera" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblActividadPrincipalBilletera" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ACT_PRINCIPAL")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="select" Text="Seleccionar">
                                    <ItemStyle ForeColor="#333399" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div class="col-2 caja" style="margin-top:10px" id="pnlSubidaMasivo" runat="server" visible="false" >
                    <fieldset>
                        <legend>SUBIDA MASIVA DE IMAGENES:</legend> 
                        <div class="col-4">
                            <asp:FileUpload ID="FileUploadMasivo" runat="server" AllowMultiple="false" />                
                    
                        </div>
                        <div class="col-4 caja">
                            <asp:Button ID="btnSubidaMasivo" Text="SubirImagenLogo" OnClick="btnSubidaMasivo_Click" runat="server" CssClass="col-10"/>                        
                        </div>
                    </fieldset>
                </div>
            </div>

            

            <!-- Pantalla Edicion -->
            <div class="col-10 caja" style="margin-top:10px" id="panelIngEdt" runat="server">
                <fieldset>
                    <!-- Titulo Edicion  -->
                    <legend>INGRESO/EDICIÓN COMERCIO:</legend>                    
                
                    <!-- Pantalla Edicion/Registro -->
                    <div class="col-10 flex">                  
                        <div class="col-6">                      
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label1" runat="server" Text="Código:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:Label ID="lblCodigoInstitucion" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    <asp:Label ID="lblCodigoSucP" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label3" runat="server" Text="Nombre:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtSocio" OnBlur="CargarDatos()" runat="server" CssClass="col-2" TabIndex="2"></asp:TextBox>
                                    <asp:TextBox ID="txtNombreInstitucion" runat="server" CssClass="col-7"></asp:TextBox>
                                    <asp:TextBox ID="txtResponsableInstitucion" runat="server" Visible="false"></asp:TextBox>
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

                            <div style="display: none">
                                <asp:TextBox ID="txtModificado" runat="server"></asp:TextBox>
                            </div>
				            

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label8" runat="server" Text="Cédula/RUC:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCedulaRucResponsable" runat="server" CssClass="col-3" Enabled="false"></asp:TextBox>
                                    <asp:TextBox ID="txtCedulaResponsableInstitucion" runat="server" Visible="false"></asp:TextBox>
                                </div>
                            </div>
							
							<!-- Representante legal !-->
							<div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px" >
                                <!-- Contacto !-->
                                <div class="col-2">
                                    <asp:Label ID="lblNomRepLegal" runat="server" Text="Representante Legal:" ></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtNomRepLegal" runat="server" CssClass="col-9" 
                                        maxlength="100" onkeypress="javascript:return sololetras(event)" Enabled="false"></asp:TextBox>
                                </div>

                                <!-- Cedula !-->
                                <div class="col-1">
                                    <asp:Label ID="lblIdentiRepLegal" runat="server" Text="Cédula:"></asp:Label>
                                </div>
                                <div class="col-3">
                                     <asp:TextBox ID="txtIdentiRepLegal" runat="server" CssClass="col-7" 
                                         maxlength="20" onkeypress="javascript:return solonumeros(event)" Enabled="false"></asp:TextBox>
                                </div>
                            </div>

                            <!-- Direccion !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label16" runat="server" Text="Dirección:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDireccioninstitucion" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>

                            <!-- Correo !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label17" runat="server" Text="Correo:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCorreoInstitucion" runat="server" CssClass="col-3"></asp:TextBox>
                                </div>
                            </div>

                            <!-- Canal !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="lblCanal" runat="server" Text="Canal:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:DropDownList ID="ddlCanal" runat="server"  Style="margin-left: 1px" CssClass="col-3"  >
                                        <asp:ListItem Value="A">APP</asp:ListItem>
                                        <asp:ListItem Value="W">WEB</asp:ListItem>
                                        <asp:ListItem Value="F" Selected="True">Sistema Financiero</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="lblRucActivo" runat="server" Text="Tiene RUC activo:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:DropDownList ID="ddlRucActivo" runat="server" CssClass="col-3" OnSelectedIndexChanged="ddlRucActivo_SelectedIndexChanged" AutoPostBack="True">
                                        <asp:ListItem Value="" Selected="True">Seleccionar...</asp:ListItem>
                                        <asp:ListItem Value="SI">SI</asp:ListItem>
                                        <asp:ListItem Value="NO">NO</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="lblActividadEconomica" runat="server" Text="Actividad Económica:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtActividadEconomica" runat="server" CssClass="col-3" Enabled="False"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                 <div class="col-3" style="margin: 0px 0px 0px auto; margin-top: 20px">
                                    <asp:Button ID="btnCrearConv" runat="server" CssClass="col-10" Text="CREAR CONVENIOS" OnClick="btnCrearConvenio" Enabled="false"/>
                                </div>
                                <div class="col-3" style="margin: 0px 0px 0px auto; margin-top: 20px">
                                    <asp:Button ID="Button6" runat="server" CssClass="col-10" Text="GENERAR QR" OnClick="btnGenerarQR" Visible="false"/>
                                </div>
                               
                            </div>

                            <!-- N. Ident. Comercio !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px" >
                                <div class="col-2">
                                    <asp:Label ID="Label18" runat="server" Text="N. Ident. Comercio:" Visible="false"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtNroComercio" runat="server" CssClass="col-3" Enabled="false"  Visible="false"></asp:TextBox>
                                </div>
                            </div>

                            <!-- Estado -->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label4" runat="server" Text="Estado:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:DropDownList ID="ddlEstado" runat="server" CssClass="col-3">
                                        <asp:ListItem Value="A">Activo</asp:ListItem>
                                        <asp:ListItem Value="I">Inactivo</asp:ListItem>
                                        <asp:ListItem Value="R">Restringido</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <!-- Establecimiento -->

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
					            <div class="col-2">
						            <asp:Label ID="Label14" runat="server" Text="Establecimiento :"></asp:Label>
					            </div>
					            <div class="col-8">
						            <asp:TextBox ID="txtEstablecimiento" runat="server" CssClass="col-9" style="text-transform:uppercase;"></asp:TextBox>
					            </div>
				            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px" >
					            <div class="col-2">
						            <asp:Label ID="Label36" runat="server" Text="Número de Sucursal :" Visible="false"></asp:Label>
					            </div>
					            <div class="col-4">
						            <asp:TextBox ID="txtNroSucursalEstablecimiento" runat="server" Enabled="false" CssClass="col-9" Visible="false"></asp:TextBox>
					            </div>
                                <div class="col-1">
						            <asp:Label ID="Label37" runat="server" Text="Número de QR colocados :" Visible="false"></asp:Label>
					            </div>
					            <div class="col-3">
						            <asp:TextBox ID="txtQrColocado" runat="server" CssClass="col-6" Visible="false"></asp:TextBox>                                    
					            </div>
				            </div>

                            <!-- HORARIO -->

                            <div class="col-10 flex flex-wrap flex-align-items-center flex-align-content-center">
                                <div class="col-2">
                                    <asp:Label ID="lblHorario" runat="server" Text="Días de atención: " ></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDiasAtencion" runat="server" CssClass="col-9" ></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px" >
                                <div class="col-2">
                                    <asp:Label ID="lblHorarioAtenc" runat="server" Text="Horario de atención: "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtHorarioAtencion" runat="server" CssClass="col-9" ></asp:TextBox>
                                </div>
                            </div>
                            
                            <!-- Clave -->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label13" runat="server" Text="Clave: "  Visible="false"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtClaveInstitucion" CssClass="col-9" runat="server" Enabled="false"  Visible="false"></asp:TextBox>
                                </div>
                            </div>

                            <!-- Fechas Vigencia convenio !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label5" runat="server" Text="Fecha Vig.Ini.:"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtFechaVigIni" runat="server" CssClass="col-6" AutoPostBack="true" OnTextChanged="txtFechaVigIni_TextChanged"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskFecha" runat="server" TargetControlID="txtFechaVigIni" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="20" />
                                    <asp:CalendarExtender ID="txtFechaVigIni_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaVigIni" />
                                </div>
                                <div class="col-1">
                                    <asp:Label ID="Label6" runat="server" Text="Fecha Fin.:"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtFechaVigFinal" runat="server" CssClass="col-6" AutoPostBack="true" OnTextChanged="txtFechaVigFinal_TextChanged"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaVigFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="20" />
                                    <asp:CalendarExtender ID="txtFechaVigFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaVigFinal" />
                                </div>
                            </div>

                            <!-- Datos Contacto !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <!-- Contacto !-->
                                <div class="col-2">
                                    <asp:Label ID="Label7" runat="server" Text="Contacto:"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtResponsableIns" runat="server" CssClass="col-9" 
                                        maxlength="100" onkeypress="javascript:return sololetras(event)"></asp:TextBox>
                                </div>

                                <!-- Telefono !-->
                                <div class="col-1">
                                    <asp:Label ID="Label19" runat="server" Text="Teléfono:"></asp:Label>
                                </div>
                                <div class="col-3">
                                     <asp:TextBox ID="txtTelfInstitucion" runat="server" CssClass="col-7" 
                                         maxlength="20" onkeypress="javascript:return solonumeros(event)"></asp:TextBox>
                                </div>
                            </div>

                            <!-- FormasPago !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label33" runat="server" Text="Formas de Pago:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:GridView ID="grdFormasPago" runat="server" Width="90%" CssClass="table col-9" EmptyDataText="No se han parametrizado formas de pago..."
                                        AutoGenerateColumns="False" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        >
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdFP" Text='<%# Eval("id") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreFP" Text='<%# Eval("NOMBRE") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Selección">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="cbxSelectFP" runat="server" OnCheckedChanged="Check_ClickedFP" AutoPostBack="True" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Beneficio">
                                                <ItemTemplate>
                                                    <div class="col-10 flex flex-just-start txt-align-left" >
                                                        <asp:Label ID="lblTipoBenef" runat="server" Text="Beneficios:" Visible="false"></asp:Label>
                                                    </div>
                                                    <asp:DropDownList ID="ddlBeneficio" runat="server" CssClass="col-8" Visible="false" style="margin-bottom:5px" AutoPostBack="true" OnTextChanged="ddlBeneficio_TextChanged">
                                                        <asp:ListItem Value="D">Descuentos</asp:ListItem>
                                                        <asp:ListItem Value="P">Productos gratis</asp:ListItem>
                                                        <asp:ListItem Value="O">Otros</asp:ListItem>
                                                    </asp:DropDownList>

                                                    <div class="col-10 flex flex-just-start txt-align-left">
                                                        <asp:Label ID="lblObsBeneficio" runat="server" Text="Observación:"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtBeneficioFp" runat="server" CssClass="col-10" Enabled="false" AutoPostBack="true" OnTextChanged="txtBeneficioFp_TextChanged"></asp:TextBox>

                                                    <div class="col-10 flex flex-just-start txt-align-left" style="margin-top:5px">
                                                        <asp:Label ID="lblDesdeF" runat="server" Text="Desde:" Visible="false"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtBeneficioDesde" runat="server" CssClass="col-6" Visible ="false" AutoPostBack="true" OnTextChanged="txtFechaVigIniBenef_TextChanged"></asp:TextBox>
                                                        <asp:MaskedEditExtender
                                                            ID="MaskFecha" runat="server" TargetControlID="txtBeneficioDesde" Mask="99/99/9999" MessageValidatorTip="true"
                                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True"  />
                                                        <asp:ImageButton ID="imgPopupBenDesd" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="20" Visible ="false" />
                                                        <asp:CalendarExtender ID="txtBeneficioDesde_CalendarExtender" PopupButtonID="imgPopupBenDesd" runat="server" Format="dd/MM/yyyy" TargetControlID="txtBeneficioDesde" />
                                                    </div>

                                                    <div class="col-10 flex flex-just-start txt-align-left" style="margin-top:5px">
                                                        <asp:Label ID="lblHastaF" runat="server" Text="Hasta:" Visible="false"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtBeneficioHasta" runat="server" CssClass="col-6" Visible ="false" AutoPostBack="true" OnTextChanged="txtFechaVigFinalBenef_TextChanged"></asp:TextBox>
                                                        <asp:MaskedEditExtender
                                                            ID="MaskedEditExtender1" runat="server" TargetControlID="txtBeneficioHasta" Mask="99/99/9999" MessageValidatorTip="true"
                                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True"  />
                                                        <asp:ImageButton ID="imgPopupBenHasta" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="20" Visible ="false" />
                                                        <asp:CalendarExtender ID="txtBeneficioHasta_CalendarExtender1" PopupButtonID="imgPopupBenHasta" runat="server" Format="dd/MM/yyyy" TargetControlID="txtBeneficioHasta" />
                                                    </div>                                                    

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px" >
                                <div class="col-2">
                                    <asp:TextBox ID="lblverificaCambio" runat="server" Visible="false" AutoPostBack="true" Text="NO"></asp:TextBox>
                                </div>
                                <div class="col-2">
                                    <asp:TextBox ID="txtBenFdesdeBase" runat="server" Visible="false" AutoPostBack="true" ></asp:TextBox>
                                </div>
                                <div class="col-2">
                                    <asp:TextBox ID="txtBenFHastaBase" runat="server" Visible="false" AutoPostBack="true" ></asp:TextBox>
                                </div>
                                <div class="col-2">

                                </div>
                            </div>

                            <!-- Categoria !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label20" runat="server" Text="Categoría:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:DropDownList ID="ddlCategoriaServ" Font-Bold="false" CssClass="txt-medium col-9" runat="server" AppendDataBoundItems="true" >
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <!-- Beneficios !-->
                            <!-- <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="Label21" runat="server" Text="Beneficios:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtBeneficiosInst" runat="server" CssClass="col-10"></asp:TextBox>
                                </div>
                            </div> -->    
                            
                            <!-- Actividad Principal --> 
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label211" runat="server" Text="Actividad Principal:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:DropDownList ID="ddlActividadPrinServ" Font-Bold="false" CssClass="txt-medium col-9" runat="server" AppendDataBoundItems="true" Visible =" false">
                                        <asp:ListItem Text="Seleccionar" Value="0" />
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtActividadCodigo" runat="server" CssClass="col-9" maxlength="450" Enable="false" Visible="false"></asp:TextBox>
                                    <asp:TextBox ID="txtActividadP" runat="server" CssClass="col-9" maxlength="450" Enable="false" Visible="false"></asp:TextBox>
                                    <asp:TextBox ID="txtActividadBilletera" runat="server" CssClass="col-9" maxlength="450" Visible="true"></asp:TextBox><!-- Control anterior queda deshabilitadom pero se usa para el envio de info -->
                                </div>
                                
                            </div>
                            

                            <!-- Descripcion Actividad --> 
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label34" runat="server" Text="Descripción Actividad:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDescActividad" runat="server" CssClass="col-9" maxlength="450"></asp:TextBox>
                                </div>
                            </div>

                            <!-- Metodo de control !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px; display:none">
                                <div class="col-2">
                                    <asp:Label runat="server" Text="Método de Control:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:GridView ID="grdMetodoControlComercio" runat="server" Width="90%" CssClass="table col-9" EmptyDataText="No se han parametrizado métodos de Control para comercios electronicos..."
                                        AutoGenerateColumns="False" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="ID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdMC" Text='<%# Eval("id") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescMC" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Selección">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="cbxSelectMC" runat="server"/>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>

                            <!-- Datos de la Cuenta !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                                <div class="col-2">
                                    <asp:Label ID="Label11" runat="server" Text="Producto"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtCodigoProducto" runat="server" CssClass="col-9" Enabled="false"></asp:TextBox>
                                </div>

                                <div class="col-1">
                                    <asp:Label ID="Label10" runat="server" Text="Número Cuenta:"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtNumeroCuenta" runat="server" CssClass="col-7" Enabled="false"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10" style="display:none">
                                <asp:Label ID="lblRowNumCTA" runat="server" Text="0"></asp:Label>
                            </div>

                            <!-- Tabla con datos de las cuentas del cliente -->
                            <div class="col-10" style="margin-top: 5px">
                                <div class="tablaFija">
                                    <asp:GridView ID="grdCuentas" runat="server" Width="100%" CssClass="table" EmptyDataText="El socio no tiene cuentas..."
                                        AutoGenerateColumns="False" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        OnRowCommand="grdCuentas_RowCommand">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoProductoGRDCTA" Text='<%# Eval("codigo_producto") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Producto">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreProductoGRDCTA" Text='<%# Eval("nombre_producto") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="# Cuenta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroCuentaGRDCTA" Text='<%# Eval("cuen_numero_cuenta") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nom.Cuenta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreCuentaGRDCTA" Text='<%# Eval("cuen_nombre") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="select" Text="seleccionar" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>

                            <!-- Colocación QR -->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                                <div class="col-2">
                                    <asp:Label ID="lblColocacionQr1" runat="server" Text="Colocación QR:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:DropDownList ID="ddlColocacionQr" Font-Bold="false" CssClass="txt-medium col-2" runat="server" 
                                        AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="ddlQrColocado_SelectedIndexChanged">
                                        <asp:ListItem Value="S">Si</asp:ListItem>
                                        <asp:ListItem Value="N"  Selected="True">No</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <!-- Colocación Rompetráfico -->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                                <div class="col-2">
                                    <asp:Label ID="Label38" runat="server" Text="Colocación Rompetráfico:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:DropDownList ID="ddlColocacionRompe" Font-Bold="false" CssClass="txt-medium col-2" runat="server" 
                                        AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="ddlRompeColocado_SelectedIndexChanged">
                                        <asp:ListItem Value="S">Si</asp:ListItem>
                                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            
                            <!-- Fecha Colocación -->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                                <div class="col-2">
                                    <asp:Label ID="lblFechaColoca" runat="server" Text="Fecha Colocación:" ></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtFechaColocacion" runat="server" CssClass="col-3" AutoPostBack="true" OnTextChanged="txtFechaColocacion_TextChanged"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender4" runat="server" TargetControlID="txtFechaColocacion" Mask="99/99/9999" MessageValidatorTip="true"
                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True"  />
                                    <asp:ImageButton ID="imgPopupFechaColoc" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="20"/>
                                    <asp:CalendarExtender ID="txtFechaColocacion_CalendarExtender1" PopupButtonID="imgPopupFechaColoc" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaColocacion"/>
                                </div>
                            </div>
                        </div>

                        <div class="col-4">    
                            <!-- Imagen Comercio Electronico -->
                            <div class="col-10" style="margin-bottom: 70px">
                                <div class="txt-align-center">
                                    <asp:Label ID="Label32" runat="server" Text="Imágen" Font-Bold="true"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="lblLogoHdn" runat="server" Enabled="false" Style="display:none"></asp:TextBox>
                                    <asp:Image ID="ImageLogo" runat="server" Height="200px" Width="200px" />
                                    <br />
                                    <asp:FileUpload ID="FileUpload1" onchange="previewFileD1(this)" runat="server" style="color: transparent; width:150px;"  />    
                                    <asp:Button ID="UploadButton" runat="server" Text="Cargar" OnClick="UploadButton_Click" />
                                    <asp:CustomValidator ID="ctmValidaFileUpload1" runat="server" ControlToValidate="FileUpload1" ErrorMessage="No puede subir archivo muy extenso"
                                        OnServerValidate="ctmValidaFileUpload1_ServerValidate" ></asp:CustomValidator>
                                </div>
                                <div class="txt-align-center" runat="server" id="divFileUpload3">
                                    <asp:FileUpload ID="FileUpload3" runat="server" AllowMultiple="true" />                                     
                                     <hr />
                                     <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="true" ShowHeader="true">
                                                <Columns>
                                                    <asp:BoundField DataField="Text" />
                                                    <asp:ImageField DataImageUrlField="Value" ControlStyle-Height="100" ControlStyle-Width="100" />
                                                </Columns>
                                     </asp:GridView>

                                </div>
                            </div>

                            <!-- Provincia - canton -->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label22" runat="server" Text="Provincia: "></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:DropDownList ID="ddlProvincia" runat="server" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlProvincia_SelectedIndexChanged"></asp:DropDownList>
                                </div>

                                <div class="col-1">
                                    <asp:Label ID="Label23" runat="server" Text="Cantón:"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:DropDownList ID="ddlCiudad" runat="server" CssClass="col-7"></asp:DropDownList>
                                </div>
                            </div>

                            <!-- Ubicacion latitud - longitud -->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label runat="server" Text="Latitud: "></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtLatitud" runat="server" CssClass="col-9" OnTextChanged="txtLatitud_TextChanged"></asp:TextBox>
                                    <asp:HiddenField ID="hLatitud" runat="server" />
                                </div>

                                <div class="col-1">
                                    <asp:Label ID="Label35" runat="server" Text="Longitud:"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtLongitud" runat="server" CssClass="col-9" OnTextChanged="txtLongitud_TextChanged"></asp:TextBox>
                                    <asp:HiddenField ID="hLongitud" runat="server" />
                                </div>

                                <div class="col-2 flex flex-align-items-center">
                                    <asp:LinkButton ID="LinkButtonMapa" OnClick="LinkButtonMapa_Click" runat="server">Ver Mapa</asp:LinkButton>
                                </div>
                                <div class="col-8 flex flex-align-items-center">
                                    <div id="map_populate" style="width: 100%; height: 500px; border: 5px solid #5E5454; display:none">
                                        </div>
                                </div>
                            </div>

                             <!-- Url !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label24" runat="server" Text="Link Url:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtUrlInstitucion" runat="server" CssClass="col-3"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label42" runat="server" Text="Red Social Principal:"></asp:Label>
                                </div>
                                <div class="col-8" >
                                     <asp:TextBox ID="txtRedesInstitucion" runat="server" CssClass="col-3"></asp:TextBox>
                                </div>
                            </div>
                            <!-- Redes Sociales !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label25" runat="server" Text="Otras Redes Sociales:"></asp:Label>
                                </div>
                                <div class="col-8" >
                                    
                                        <table id="tblRedes" runat="server" class="col-6">
                                            <tr>
                                                <td><asp:CheckBox ID="chkfcbk" runat="server" Text="Facebook" AutoPostBack="true" OnCheckedChanged="chkfcbk_CheckedChanged"> </asp:CheckBox></td>
                                                <td><asp:TextBox ID="txtfcbk" runat="server" style="width:180%" Visible="false"></asp:TextBox></td>
                                            </tr>  
                                             <tr>
                                                <td><asp:CheckBox ID="chktktk" runat="server" Text="Tiktok" AutoPostBack="true" OnCheckedChanged="chktktk_CheckedChanged" > </asp:CheckBox></td>
                                                <td><asp:TextBox ID="txttktk" runat="server" style="width:180%" ></asp:TextBox></td>
                                            </tr>  
                                             <tr>
                                                <td><asp:CheckBox ID="chktwttr" runat="server" Text="Twitter" AutoPostBack="true" OnCheckedChanged="chktwttr_CheckedChanged"> </asp:CheckBox></td>
                                                <td><asp:TextBox ID="txttwttr" runat="server" style="width:180%" ></asp:TextBox></td>
                                            </tr>  
                                            <tr>
                                                <td><asp:CheckBox ID="chkinst" runat="server" Text="Instagram" AutoPostBack="true" OnCheckedChanged="chkinst_CheckedChanged"> </asp:CheckBox></td>
                                                <td><asp:TextBox ID="txtinst" runat="server" style="width:180%" ></asp:TextBox></td>
                                            </tr>  
                                            <tr>
                                                <td><asp:CheckBox ID="chkytb" runat="server" Text="Youtube" AutoPostBack="true" OnCheckedChanged="chkytb_CheckedChanged"> </asp:CheckBox></td>
                                                <td><asp:TextBox ID="txtytb" runat="server" style="width:180%" ></asp:TextBox></td>
                                            </tr>  
                                        </table>
                                </div>
                            </div>

                            <!-- Observaciones !-->
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label9" runat="server" Text="Observaciones:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtObservaciones" runat="server" CssClass="col-9" TextMode="MultiLine" Height="70px" maxlength="450"></asp:TextBox>
                                </div>
                            </div>

                            <!-- Tipo Contrato !-->
                            <asp:Label ID="lblTieneContrato" runat="server" Text="0" Visible="false"></asp:Label>
                            <asp:Label ID="lblFechaContrato" runat="server" Text="0" Visible="false"></asp:Label>
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label runat="server" Text="Tipo Contrato:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:GridView ID="grdTipoContrato" runat="server" Width="100%" CssClass="table" EmptyDataText="No se han parametrizado tipos de contrato para comercios electronicos..."
                                        AutoGenerateColumns="False" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="ID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdTipoContrato" Text='<%# Eval("id") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescTipoContrato" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Selección">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="cbxSelectTipoContrato" runat="server"/>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>  
                            
                            <div class="col-3" style="margin: 0px 0px 0px auto; margin-top: 20px">
                                <asp:Button ID="btnImprimirContrato" runat="server" CssClass="col-10" Text="Generar Contrato" OnClick="btnConfirmaGenerarContrato"/>
                            </div>
                            <div class="col-3" style="margin: 0px 0px 0px auto; margin-top: 20px" >
                                <asp:Button ID="btnDigitalizar" runat="server" CssClass="col-10" Text="Digitalizar Contrato" OnClick="btnDigitalizarConvenio"  />
                            </div>
                            <div class="col-3" style="margin: 0px 0px 0px auto; margin-top: 20px; display:none">
                                <asp:Button ID="btnEliminarContrato" runat="server" CssClass="col-10" Text="Eliminar Contrato" OnClick="btnConfirmaEliminarContrato" Visible="false"/>
                            </div>
                            <div class="col-3" style="margin: 0px 0px 0px auto; margin-top: 20px">
                                <asp:Button ID="btnImprimirAdendum" runat="server" CssClass="col-10" Text="Imprimir Adendum" OnClick="btnImprimirAdendum1" Enabled =" false"/>
                            </div>
                        </div>                    
                    </div>
                    <asp:Label ID="lblBase64Doc" runat="server" Text="" Visible="false"></asp:Label>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top:20px">                    
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardar_Click" Height="100px"/>
                        </div>
                        <!--Modificar -->
                        <div class="col-2 caja">
                            <asp:Button ID="btnModificar" runat="server" CssClass="col-10" Text="Modificar" OnClick="btnModificar_Click" Height="100px" Visible="false" Enabled="false"/>
                        </div>
                        <!-- boton de eliminar/Caducar-->
                        <div class="col-2 caja">
                            <asp:Button ID="btnEliminar" runat="server" CssClass="col-10" Text="Eliminar" OnClick="btnEliminar_Click" />
                        </div> 
                    </div>
                </fieldset>
            </div>
            
            <!-- Ingreso de Sucursales -->
            <div class="col-10 caja" style="margin-top:10px" id="panelSucursalIngEdt" runat="server">                
                <fieldset>
                    <!-- Titulo Edicion  -->
                    <legend>INGRESO/EDICIÓN SUCURSAL:</legend> 
                    <div class="col-10 flex" >                        
                        <div class="col-4 caja">
                            <div class="col-10 txt-align-center">
                                <p><b>Sucursales:</b></p>
                                <br />
                            </div>
                            <div class="col-10" style="margin-top: 5px">
                                <div class="tablaFija" style="overflow-y: scroll; height: 250px">
                                    <asp:Label ID="lblTempSuc" runat="server" Text="0" Visible="true"></asp:Label>
                                    <asp:Label ID="lblCodSucursal" runat="server" Text="0" Visible="true"></asp:Label>
                                    <asp:Label ID="lblIsEditSucursal" runat="server" Text="0" Visible="true"></asp:Label>
                                    <asp:GridView ID="grdSucursalesBilletera" runat="server" Width="100%" CssClass="table" EmptyDataText="El socio no tiene sucursales..."
                                        AutoGenerateColumns="False" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        OnRowCommand="grdSucursales_RowCommand">
                                        <AlternatingRowStyle BackColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcbs_codigo" Text='<%# Eval("cbs_codigo") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Dirección">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcbs_direccion" Text='<%# Eval("cbs_direccion") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nro.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcbs_numero" Text='<%# Eval("cbs_numero") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Correo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcbs_correos" Text='<%# Eval("cbs_correos") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbltipo_suc" Text='<%# Eval("tipo_suc") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="codigoqr" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodQR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_qr")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="CBS_IDENTIFICADOR_QR" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcbs_id_qr" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CBS_IDENTIFICADOR_QR")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="contacto" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcbs_contacto" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CBS_CONTACTO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="telefono" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcbs_telefono" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CBS_TELEFONO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="fechaini" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcbs_fecha_ini" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_VIGINCIA_INCIAL")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="fechaFin" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcbs_fecha_fin" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_VIGENCIA_FINAL")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="URL_QR" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lburl_qr" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "URL_QR")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="latitud" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbLatSucTable" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CBS_LATITUD")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="longitud" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbLongSucTable" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CBS_LONGITUD")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="num_qr_colocado_suc" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbNroQrColocadoSucursal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "QR_COLOCADO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="cantidad_sucursal" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCantidadSucursal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SUCURSAL")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="nom_establecimiento_suc" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbNomEstaSucTable" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CBS_NOMBRE")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="cod_provincia_sucursal" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProvinciaSucursal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID_PROVINCIA_SUCURSAL")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="cod_ciudad_sucursal" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCiudadSucursal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID_CIUDAD_SUCURSAL")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="sector_referencia" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSectorReferencia" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SECTOR_REFERENCIA")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="select" Text="seleccionar" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <!-- Botones de añadir Sucuarsales -->
                            <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">                    
                                <div class="col-4 caja">
                                    <asp:Button ID="Button4" runat="server" CssClass="col-10" Text="Añadir Sucursal" OnClick="btnAddSucursal_Click" />
                                </div>
                            </div>
                        </div>

                        <div class="col-6 caja" style="margin-left: 10px">
                            <div class="col-10" runat="server" id="div_add_sucursal" visible="false">
                                <div class="col-10 txt-align-center">
                                    <h4 id="lblTitleSuc" runat="server">Añadir Sucursales:</h4>
                                </div>
                                <!-- Nombre Establecimiento Sucursales -->
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label runat="server" Text="Nombre Sucursal:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="lblNombreEstabSuc" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>
                                <!-- Numero Sucursal y Qr -->
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label runat="server" Text="Número de Sucursal: "></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtNroSucursalDetalle" runat="server" CssClass="col-9" Enabled="false"></asp:TextBox>
                                    </div>

                                    <div class="col-2">
                                        <asp:Label runat="server" Text="Número de QR colocados:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtQrColocadosDetalle" runat="server" CssClass="col-6"></asp:TextBox>
                                        <asp:Button ID="btnSucQrColocado" runat="server" Text="..." OnClick="btnSucQrColocado_Click"/>
                                        <asp:ModalPopupExtender ID="ModalPopupExtender6" runat="server"
                                            TargetControlID="btnSucQrColocado"
                                            BackgroundCssClass="ModalPopupBG" 
                                            PopupControlID="pnlQrColocado" Enabled="true">
                                        </asp:ModalPopupExtender> 
                                    </div>
                                </div>
                                <!-- Provincia - canton - Sucursales -->
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label43" runat="server" Text="Provincia: "></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:DropDownList ID="ddlProvinciaSuc" runat="server" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlProvinciaSuc_SelectedIndexChanged"></asp:DropDownList>
                                    </div>

                                    <div class="col-1">
                                        <asp:Label ID="Label44" runat="server" Text="Cantón:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:DropDownList ID="ddlCiudadSuc" runat="server" CssClass="col-7"></asp:DropDownList>
                                    </div>
                                </div>
                                <!-- Direccion Sucursales -->
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label26" runat="server" Text="Direccion:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="lblDireccionSuc" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <!-- Sector/Referencia Sucursales -->
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label45" runat="server" Text="Sector/Referencia:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtSectorRef" runat="server" CssClass="col-9" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>

                                <!-- Ubicacion latitud - longitud -->
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label runat="server" Text="Latitud: "></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="lblLatitudSuc" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>

                                    <div class="col-1">
                                        <asp:Label runat="server" Text="Longitud:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="lblLongitudSuc" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <!-- Correo de Sucursales -->
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label27" runat="server" Text="Correo:"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="lblCorreoSuc" runat="server" CssClass="col-9"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="idrglExpEmail" runat="server" ErrorMessage="Correo Inválido" ControlToValidate="lblCorreoSuc"
                                                            ValidationExpression="^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$" />
                                    </div>
                                </div>

                                <!-- Contacto de Sucursales -->
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label28" runat="server" Text="Contacto:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="lblContactoSuc" runat="server" CssClass="col-9" MaxLength="100"></asp:TextBox>
                                    </div>
                                </div>

                                <!-- Fechas de Sucursales -->
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label29" runat="server" Text="Fecha Vig.Ini.:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtFechaVigIniSuc" runat="server" CssClass="col-6"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaVigIniSuc" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="ImageButton2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="20" />
                                        <asp:CalendarExtender ID="CalendarExtender3" PopupButtonID="ImageButton2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaVigIniSuc" />
                                    </div>

                                        <div class="col-2">
                                        <asp:Label ID="Label30" runat="server" Text="Fecha Vig.Fin.:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtFechaVigFinalSuc" runat="server" CssClass="col-6"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaVigFinalSuc" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="ImageButton3" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="20" />
                                        <asp:CalendarExtender ID="CalendarExtender4" PopupButtonID="ImageButton3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaVigFinalSuc" />
                                    </div>
                                </div>

                                <!-- Telefono de Sucuarsales -->
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label31" runat="server" Text="Teléfono:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="lblTelfSuc" runat="server" CssClass="col-9" MaxLength="20"></asp:TextBox>
                                    </div>
                                </div>

                                <!-- FileUpload para carga de imagenes -->
                               <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label40" runat="server" Text="Imágen:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                    <asp:FileUpload ID="FileUploadSucursal" runat="server" AllowMultiple="true" />
                                        <hr />
                                        <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="true" ShowHeader="true">
                                                <Columns>
                                                    <asp:BoundField DataField="Text" />
                                                    <asp:ImageField DataImageUrlField="Value" ControlStyle-Height="100" ControlStyle-Width="100" />
                                                </Columns>
                                        </asp:GridView>
                                        <asp:TextBox ID="txtnroImgRecuperados" runat="server" Text="" Visible="false" />
                                    </div>                                   
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">                                    
                                    <div class="col-2">
                                        <asp:Label ID="Label41" runat="server" Text=""></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Image ID="ImageSuc1" runat="server"  Height="50px" Width="50px" />
                                        <asp:Image ID="ImageSuc2" runat="server"  Height="50px" Width="50px" />
                                        <asp:Image ID="ImageSuc3" runat="server"  Height="50px" Width="50px" />
                                        <asp:Image ID="ImageSuc4" runat="server"  Height="50px" Width="50px" />                                        
                                    </div>
                                    <asp:TextBox ID="txtImgSucHdn1" runat="server" Enabled="false" Style="display:none"></asp:TextBox>
                                    <asp:TextBox ID="txtImgSucHdn2" runat="server" Enabled="false" Style="display:none"></asp:TextBox>
                                    <asp:TextBox ID="txtImgSucHdn3" runat="server" Enabled="false" Style="display:none"></asp:TextBox>
                                    <asp:TextBox ID="txtImgSucHdn4" runat="server" Enabled="false" Style="display:none"></asp:TextBox>
                                </div>

                                <!-- Botones de añadir Sucuarsales -->
                                <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 20px">                    
                                    <div class="col-2 caja">
                                        <asp:Button ID="Button3" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardarSuc_Click" />
                                    </div>

                                    <div class="col-2 caja">
                                        <asp:Button ID="Button5" runat="server" CssClass="col-10" Text="Cancelar" OnClick="btnCancelarSuc_Click" />
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnQRGEN" runat="server" CssClass="col-10" Text="Ver Código QR" OnClick="btnQr_Click"/>
                                    </div>
                            
                                    <asp:Button ID="btnShowQr" runat="server" CssClass="col-10" style="display:none"/>
                                    <asp:ModalPopupExtender 
                                            ID="ModalPopupExtenderQR" TargetControlID="btnShowQr"
                                            PopupControlID="pnlViewQR" runat="server" CancelControlID="btnCancelpnl" BehaviorID="RequoteModal">  
                                    </asp:ModalPopupExtender>

                                    
                                    
                                </div>
                            </div>
                        </div>
                    </div>
                </fieldset>                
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

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>

            <div id="panelSocios" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="../ListadoBilleteraPopup.aspx?tipo=1&producto=1&moneda=1&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <!-- Bloque para visualizar el Codigo QR -->
            <asp:Panel ID="pnlViewQR" runat="server"  CssClass="modal" style="display:none">
                 <div class="modal-container col-4">
                    <div class="modal-header" style="text-align: center">
                        <div class="TitlebarLeft" style="text-align: center">
                            <h4>Visor de Codigo QR</h4>
                        </div>
                        
                        <div class="TitlebarRight" onclick="cancelB();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div> 
                    </div>

                    <div class="modal-content">
                       <div class="txt-align-center">
                            <asp:Label ID="Label15" runat="server" Text="Código QR"></asp:Label>
                            <br />
                            <asp:Image ID="imgQR" runat="server" Height="300px" Width="300px" />
                       </div>
                    </div>

                    <div style="display: none">
                        <input id="btnCancelpnl" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                    </div>
                </div>
            </asp:Panel>

            <!-- Modal para registrar los correos electrónicos y celulares de QR colocados-->
            <asp:Panel ID="pnlQrColocado" CssClass="modal" runat="server" style="display:none">
                <div id="DivQrColocado" class="modal-container col-7">
                    <div id="QrPopupHeader" class="modal-header" >
                        <div>
                            <h2>Número de QR colocados: <asp:Label ID="lblTituloNroQr" runat="server" style="font-family: fantasy; font-size:larger"></asp:Label></h2><h2></h2>                            
                        </div>                        

                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10">
                                <asp:Label ID="lblMensajeDesgloseEfec" runat="server"></asp:Label>
                            </div>
                            
                            <div class="col-10">
                                <asp:Panel ID="Panel5" runat="server" Height="400px"  ScrollBars="Vertical">
                                    <asp:Table ID="idTableDtQrCol" >
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblQrCorreo" runat="server" CssClass="lbl" Text="Correo "></asp:Label>
                                            </td>                                            
                                            <td>                                                
                                                <asp:TextBox ID="txtQrCorreo" runat="server" Font-Size="14px" placeholder="ejemplo@servidor.com"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExprQrCorreo" runat="server" ErrorMessage="Correo Inválido" style="color: red" ControlToValidate="txtQrCorreo"
                                                            ValidationExpression="^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$" Font-Bold="true" />
                                            </td>                                            
                                            <td>
                                                <asp:Label ID="lblQrCelular" runat="server" CssClass="lbl" Text="Celular" ></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtQrCelular" runat="server" Font-Size="14px" placeholder="0987654321"
                                                            CausesValidation="true" ValidationGroup="okButton" 
                                                            onkeypress="javascript:return solonumeros(event)" MaxLength="12"></asp:TextBox>                                                
                                            </td>
                                            <td>
                                                <asp:Button ID="btnAgregaContacto" runat="server" Font-Size="14px" Text="+" OnClick="btnAgregaContacto_Click"></asp:Button>
                                            </td>
                                        </tr>
                                        <tr>
                                            
                                        </tr>
                                    </asp:Table>
                                    <div>
                                    
                                        <asp:GridView ID="grdContactoQr" runat="server" Width="90%" CssClass="table col-9" EmptyDataText="No se han parametrizado contactos de codigos QR..."
                                                AutoGenerateColumns="False" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" 
                                             OnRowCommand="grdContactoQr_RowCommand" OnRowDeleting="grdContactoQr_RowDeleting" >
                                            
                                            <Columns>                                                
                                                <asp:TemplateField HeaderText="Id" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtContactoQrId" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.id") %>' Width="50px" Enabled="false" ></asp:TextBox>
                                                    </ItemTemplate>                                                    
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Numero Contacto" >
			                                        <ItemTemplate>
				                                        <asp:TextBox ID="txtNumeroContacto" runat="server" CssClass="textbox" Width="50px"  Text='<%# DataBinder.Eval(Container, "DataItem.NUMERO_CONTACTO") %>'></asp:TextBox>

				                                        </ItemTemplate>
		                                        </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Correo Electronico">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtCorreoQr" runat="server" Width="500px" Text='<%# DataBinder.Eval(Container, "DataItem.correo") %>'   ></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="idrglExpEmail" runat="server" ErrorMessage="Correo Inválido" style="color: red" ControlToValidate="txtCorreoQr"
                                                            ValidationExpression="^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$" />
                                                    </ItemTemplate>                                                    
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Celular" >
			                                        <ItemTemplate>
				                                        <asp:TextBox ID="txtCelularQr" runat="server" CssClass="textbox" Width="200px"  
                                                            onkeypress="javascript:return solonumeros(event)" MaxLength="12"
                                                            Text='<%# DataBinder.Eval(Container, "DataItem.celular") %>'></asp:TextBox> 
				                                        </ItemTemplate>                                                  
		                                        </asp:TemplateField>

                                                <asp:TemplateField HeaderText="StrCodigoQr" >
			                                        <ItemTemplate>
				                                        <asp:Label ID="lblStrCodQr" runat="server" Width="80px"  Text='<%# DataBinder.Eval(Container, "DataItem.CBSC_IDENTIFICADOR_QR") %>'></asp:Label>
				                                        </ItemTemplate>                                                  
		                                        </asp:TemplateField>

                                                <asp:ButtonField CommandName="select" Text="VerCodigoQr" />

                                                <asp:CommandField ShowDeleteButton="true" />
                                               
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </asp:Panel>
                            </div>                            

                            <div class="col-10 flex flex-wrap">
                                <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" Style="margin-right: 5px;" class="botonesFormularios"  />
                                <input id="btnOkayfm" value="Aceptar" style="display: none" type="button" class="botonesFormularios" />                                
                            </div>
                        </div>
                    </div>                   
                </div>
            </asp:Panel>   

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />


            
            <!-- PDF MOSTRAR -->

            
            <asp:LinkButton ID="LinkButtonDOCUPDF" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUPDF" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUPDF" Drag="true"
                OkControlID="btnOkayDOCUPDF" PopupControlID="PanelDOCUPDF"
                TargetControlID="LinkButtonDOCUPDF">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUPDF" value="Done" type="button" />
                <input id="btnCancelDOCUPDF" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUPDF" type="hidden" />
            <input id="hddbase64" type="hidden" />
            <asp:Label id="lblBase64" runat="server" Visible="false"></asp:Label>
            <div id="PanelDOCUPDF" style="display: none">
                <iframe id="IframeDOCUPDF" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Label ID="lblRutasArchivos" runat="server" style="display: none"></asp:Label>
            <asp:FileUpload ID="FileUpload2" runat="server" style="display: none"/>


        </ContentTemplate>
        
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGuardar"/>
        </Triggers>

        <Triggers>
            <asp:PostBackTrigger ControlID="btnDigitalizar"/>
        </Triggers>

        <Triggers>
            <asp:PostBackTrigger ControlID="Button3"/>
        </Triggers>

        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubidaMasivo"/>
        </Triggers>
        
        <Triggers>
            <asp:PostBackTrigger ControlID="UploadButton"/>
        </Triggers>



    </asp:UpdatePanel>
</asp:Content>
