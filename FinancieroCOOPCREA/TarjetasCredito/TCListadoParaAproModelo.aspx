<%@ Page Title="Aprobación de Tarjetas de Créditos" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TCListadoParaAproModelo.aspx.cs" Inherits="Default3" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }    
    </script>

    <script>
        function NewExpanseOkay4() {
            __doPostBack("<%= btnMostrarPopDocumento.UniqueID %>", "");
        }
        function NewExpanseOkay1() {
            __doPostBack("<%= btnMostrarModalAprobacion.UniqueID %>", "");
        }

        function Cancelari() {
            __doPostBack("<%= btnConsultas.UniqueID %>", "");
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

              <div>
                    <asp:Button ID="btnConsultas" runat="server" Text="Consultar" OnClick="btnConsultas_Click1" Visible="false" EnableViewState="False" />
                </div>

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label3" runat="server" Text="Aprobación de Tarjetas de Crédito" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            

             <div style="display: none">
                    <asp:Label ID="lblCodigoSocio" runat="server"></asp:Label>
                    <asp:Label ID="lblCedula" runat="server"></asp:Label>
                    <asp:Label ID="lblCodigoSolicitud" runat="server"></asp:Label>
                    <input id="txtCodigoSocioOculto" type="hidden" />
                    <input id="txtTModalValidacion" type="hidden" />
                 <asp:Button ID="btnMostrarPopDocumento" runat="server" Text="Button" Style="display: none" OnClick="btnMostrarPopDocumento_Click" />
                 <asp:Button ID="btnMostrarModalAprobacion" runat="server" Text="Button" Style="display: none" OnClick="btnMostrarModalAprobacion_Click" />
             </div>


            <div class="col-10 flex flex-wrap">  
                <div class="col-9 caja">
                    <asp:GridView ID="grdDatos" runat="server" Width="100%"
                        CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                        AutoGenerateColumns="False" OnRowCommand="grdDatos_RowCommand" EmptyDataText="No hay solicitudes de tarjetas de crédito por aprobar...">
                        <Columns>
                            <asp:TemplateField HeaderText="Nro de solicitud">
                                <ItemTemplate>
                                    <asp:Label ID="lnkNumCreditoGRDDAT" runat="server" Text='<%# Eval("NUMERO_SOLICITUD") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaGRD" Text='<%# Bind ("ESTADO_CRED") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cupo Preaprobado">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodProductoGRD" Text='<%# Bind ("CUPO_SOLICITADO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Días Trámite">
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripProductoGRD" Text='<%# Bind ("DIAS_TRAMITE") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Codigo Agencia Sol">
                                <ItemTemplate>
                                    <asp:Label ID="lblSucursalGRD" Text='<%# Bind ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Nombre Agencia Solicitud">
                                <ItemTemplate>
                                    <asp:Label ID="lblDEscripcionSucursalGRD" Text='<%# Bind ("DESCRIPCION_SUCURSAL") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Canal de Solicitud">
                                <ItemTemplate>
                                    <asp:Label ID="lblTipoSolicitudGRD" Text='<%# Bind ("DESCRIPCION_CANAL") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha Solicitud">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaSolicitudGRD" Text='<%# Convert.ToDateTime(Eval ("FECHA_SOLICITUD")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha Revisión">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaRevisionGRD" Text='<%# Eval ("fecha_revision") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="BIN">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSocioGRD" Text='<%# Bind ("BIN") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="MARCA">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombreSocioGRD" Text='<%# Bind ("MARCA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblCoridoSocioGRD" Text='<%# Bind ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumCuotasGRD" Text='<%# Bind ("NOMBRES") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod Ejecutivo">
                                <ItemTemplate>
                                    <asp:Label ID="lblValor" Text='<%# Bind ("CODIGO_USUARIO_EJECUTIVO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Nombre Ejecutivo">
                                <ItemTemplate>
                                    <asp:Label ID="lblTasaGRD" Text='<%# Bind ("NOMBRE_EJECUTIVO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Observación">
                                <ItemTemplate>
                                    <asp:Label ID="lblOficialGRD" Text='<%# Bind ("OBSERVACION") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cedula" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCedulaGRD" Text='<%# Bind ("CEDULA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                <ItemStyle Width="60px" CssClass="txt-small" />
                            </asp:ButtonField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <asp:LinkButton ID="LinkButtonConozca" runat="server" Text=".....conce...." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtenderConozca" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelC" Drag="true" OkControlID="btnOkayC"
                PopupControlID="pnlConozca" TargetControlID="LinkButtonConozca">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayC" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
            </div>
            <div id="pnlConozca" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <!-- MODAL VALIDACIONES -->
            <asp:LinkButton ID="LinkButton6" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtenderAN" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelAN" Drag="true" OkControlID="btnOkayAN"
                OnOkScript="NewExpanseOkay4();" PopupControlID="PanelAprobAN" TargetControlID="LinkButton6">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayAN" value="Done" type="button" />
                <input id="btnCancelAN" value="Cancel" type="button" />
            </div>

            <div id="PanelAprobAN" style="display: none;">
                <iframe id="frameTCV" frameborder="0" src="PopupTCReqPoliSocio.aspx?codigoSocio=<%= lblCodigoSocio.Text %>" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

             <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButtonDOCU" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCU" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCU" Drag="true"
                OkControlID="btnOkayDOCU" PopupControlID="PanelDOCU" OnOkScript="NewExpanseOkay1();"
                TargetControlID="LinkButtonDOCU">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCU" value="Done" type="button" />
                <input id="btnCancelDOCU" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCU" type="hidden" />
            <div id="PanelDOCU" style="display: none">
                <iframe id="IframeDOCU" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

