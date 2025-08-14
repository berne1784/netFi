<%@ Page Language="C#" Title="Bandeja de Excepciones PF" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="BandejaExcepcionesPF.aspx.cs" Inherits="Caja_BandejaExcepcionesPF" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }
        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex1) { }

        }

        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop = document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex2) { }
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja de Excepciones Certificados Plazo fijo" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10" style="margin-top: 5px">
                <div id="divScroll" class="tablaFija col-10" onscroll="saveScrollPos();" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                    <asp:GridView ID="grdExcepcionesPF" runat="server" Font-Size="11px" Width="100%" AutoGenerateColumns="False" CssClass="table"
                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                        EmptyDataText="No existe ningun PF con excepciones..." OnRowCommand="grdExcepcionesPF_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <asp:DropDownList AutoPostBack="true" ID="cmbEstadoGRDPF" runat="server">
                                        <asp:ListItem Value="X">Excepción</asp:ListItem>
                                        <asp:ListItem Value="V">Autorizado</asp:ListItem>
                                        <asp:ListItem Value="N">Negado</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tipo Póliza">
                                <ItemTemplate>
                                    <asp:Label ID="lblTipoPolizaGRDPF" Font-Size="12px" Text='<%# Eval ("tipo_poliza") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Obs. Autoriza">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtObservacionesAutorizaGRDPF" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Obs.Excepciones">
                                <ItemTemplate>
                                    <asp:Label ID="lblObservacionesExceptionGRDPF" Text='<%# Bind ("OBSERVAC_EXCEPCION") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSocioGRDPF" Text='<%# Bind ("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                    <asp:Label ID="lblSocioGRDPF" Text='<%# Bind ("SOCIO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Plazo">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoPlazoGRDPF" Text='<%# Bind ("CODIGO_PLAZO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Capital">
                                <ItemTemplate>
                                    <asp:Label ID="lblCapitalGRDPF" Text='<%# Bind ("CAPITAL") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Días Plazo">
                                <ItemTemplate>
                                    <asp:Label ID="lblDiasPlazoGRDPF" Text='<%# Bind ("DIASPLAZO") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tasa Int.Param">
                                <ItemTemplate>
                                    <asp:Label ID="lblTasIntParamGRDPF" Text='<%# Eval ("TASA_INT_PARAMETROS") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tasa Int.Propuesta">
                                <ItemTemplate>
                                    <asp:Label ID="lblTasaIntPropuestaGRDPF" Text='<%# Eval ("TASA_INT_PROPUESTA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Usuario Soli.">
                                <ItemTemplate>
                                    <asp:Label ID="lblUsuarioSoliGRDPF" Font-Size="12px" Text='<%# Eval ("CODIGO_USUARIO_SOLI") %>' runat="server"></asp:Label>
                                    <asp:Label ID="lblNombreUsuSoliGRDPF" Font-Size="12px" Text='<%# Eval ("USUARIO_SOLICITA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Sucursal">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSucursalGRDPF" Font-Size="12px" Text='<%# Eval ("CODIGO_SUCURSAL") %>' runat="server"></asp:Label>
                                    <asp:Label ID="lblNombreSucursalGRDPF" Font-Size="12px" Text='<%# Eval ("SUCURSAL") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaCaptacionGRDPF" Font-Size="12px" Text='<%# Eval ("FECHA_CAPTACION") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:ButtonField CommandName="ver_pdf"  ControlStyle-CssClass="fa fa-file-pdf-o txt-big color-desire" Text="">
                                <ItemStyle ForeColor="#000066" />
                            </asp:ButtonField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <div class="col-10 flex flex-just-center">
                <div class="col-3 caja">
                    <asp:Button ID="btnGuardar" CssClass="col-10" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
                </div>
            </div>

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
            <div id="PanelDOCUPDF" style="display: none">
                <iframe id="IframeDOCUPDF" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
