<%@ Page Language="C#" Title="Impresión de Documentos" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="TCImpresionDocumentos.aspx.cs" Inherits="TarjetasCredito_TCImpresionDocumentos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script languaje="javascript" type="text/javascript">
        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosSolicitudes();
        }


        function saveScrollPostSolicitudes() {
            try {
                document.getElementById("<%=scrollPosSolicitudes.ClientID%>").value = document.getElementById("divSolicitudes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosSolicitudes() {
            try {
                document.getElementById("divSolicitudes").scrollTop = document.getElementById("<%=scrollPosSolicitudes.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosSolicitudes" name="scrollPosSolicitudes" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox runat="server" ID="OKMessageBox1" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label4" runat="server" Text="Impresión de Documentos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label1" runat="server" Text="Tipo Busqueda" ForeColor="#000066"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Busqueda por:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlBusqueda" runat="server" CssClass="col-5" AutoPostBack="True" OnSelectedIndexChanged="ddlBusqueda_SelectedIndexChanged">
                                <asp:ListItem Value="0" Selected="True">--Seleccionar--</asp:ListItem>
                                <asp:ListItem Value="NO"> Nombre </asp:ListItem>
                                <asp:ListItem Value="CE"> Cédula </asp:ListItem>
                                <asp:ListItem Value="CO"> Código </asp:ListItem>
                                <asp:ListItem Value="SU"> Lugar de entrega </asp:ListItem>
                                <asp:ListItem Value="TO"> Todos </asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div id="divReferencia" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Referencia:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="col-5" Visible="false"></asp:TextBox>
                            <asp:TextBox ID="txtCedula" runat="server" CssClass="col-5" Visible="false"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtValorAvance_FilteredTextBoxExtender" runat="server" TargetControlID="txtCedula" FilterType="Numbers"></asp:FilteredTextBoxExtender>
                            <asp:TextBox ID="txtCodigo" runat="server" CssClass="col-5" Visible="false"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtCodigo" FilterType="Numbers"></asp:FilteredTextBoxExtender>
                            <asp:DropDownList ID="ddlSucursal" runat="server" AutoPostBack="True" CssClass="col-5">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div id="div1" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnImprimirPDF" runat="server" Text="Generar PDF" CssClass="col-10" OnClick="btnImprimirPDF_Click" />
                        </div>
                    </div>
                </div>
                <div style="display: none">
                    <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                    <input id="sNumeroRegistro" type="hidden" />
                </div>
                <div class="col-7 caja">
                    <div id="divSolicitudes" onscroll="saveScrollPostSolicitudes();" class="col-10 tablaFija" style="overflow-y: scroll; height: 500px">
                        <asp:GridView ID="grdDatos" runat="server" Width="100%"
                            CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnRowDataBound="grdDatos_RowDataBound"
                            AutoGenerateColumns="False" OnRowCommand="grdDatos_RowCommand" EmptyDataText="No hay tarjetas de crédito por entregar...">
                            <Columns>
                                <asp:TemplateField HeaderText="Documento">
                                    <ItemTemplate>
                                        <%--<asp:DropDownList ID="ddlTipoDocumentoGRDDAT" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoDocumentoGRDDAT_SelectedIndexChanged">--%>
                                        <asp:DropDownList ID="ddlTipoDocumentoGRDDAT" CssClass="col-9" runat="server">
                                           <%-- <asp:ListItem Selected="True" Value="-1">--seleccionar--</asp:ListItem>
                                            <asp:ListItem Value="1">Solicitud</asp:ListItem>
                                            <asp:ListItem Value="2">Contrato</asp:ListItem>
                                            <asp:ListItem Value="3">Tarifario</asp:ListItem>
                                            <asp:ListItem Value="4">Entrega</asp:ListItem>
                                            <asp:ListItem Value="6">Seg.Desgravamen</asp:ListItem>
                                            <asp:ListItem Value="5">Todos</asp:ListItem>--%>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nro. Solicitud">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSolicitudGRD" runat="server" Text='<%# Eval("NUMERO_SOLICITUD") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nro. de Tarjeta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroTarjetaGRD" runat="server" Text='<%# Eval("ID_NUMERO_TARJETA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSocioGRD" Text='<%# Bind ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRD" Text='<%# Bind ("NOMBRES") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. de Agencia">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodAgenciaGRD" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Agencia">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAgenciaGRD" Text='<%# Bind ("DESCRIPCION_SUCURSAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cupo Aprobado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDEscripcionSucursalGRD" Text='<%# Bind ("CUPO_APROBADO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Lugar de Entrega">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodMonedaGRD" Text='<%# Bind ("DIRECCION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado de Plástico">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRD" Text='<%# Bind ("ESTADO_PLASTICO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Número Cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCuentaGRD" Text='<%# Bind ("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoSoliGRD" Text='<%# Bind ("estado_cred") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
            
            <script type="text/javascript">
                // Script para quitar el modal de "Cargando..." despues de un tiempo determinado al descargar PDFs que antes tenia que quitarse manualmente con el boton de salir (X)
                $(document).ready(function() {
                    try {
                     Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(function() {
                                             setTimeout(function() {
                                                 var updateProgress = $('[id*="UpdateProgress1"]');
                                                 if (updateProgress != null && updateProgress.is(':visible')) {
                                                     updateProgress.hide();
                                                 }
                                             }, 10000); // 10 segundos
                                         });   
                    } catch (e) {
                      console.error('ErrorEsconderModalListener:' + e);
                    }
                });                
            </script>
            
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
