<%@ Page Language="C#" Title="Autorización de Compras" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AutorizacionCompras.aspx.cs" Inherits="ActivosFijos_AutorizacionCompras" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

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
            setScrollPosComprasAutorizar();
        }
        //*******************************
        function saveScrollPosComprasAutorizar() {
            try {
                document.getElementById("<%=scrollPosComprasAutorizar.ClientID%>").value = document.getElementById("divComprasAutorizar").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosComprasAutorizar() {
            try {
                document.getElementById("divComprasAutorizar").scrollTop = document.getElementById("<%=scrollPosComprasAutorizar.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************
    </script>
    <input type="hidden" id="scrollPosComprasAutorizar" name="scrollPosComprasAutorizar" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Autorización de Compras" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center" style="margin-top:5px">
                <div class="col-5 flex flex-just-center">
                    <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small col-7" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" RepeatDirection="Horizontal" runat="server">
                        <asp:ListItem Selected="True" Value="30">Compras Activos Fijos</asp:ListItem>
                        <asp:ListItem Value="31">Compras Software</asp:ListItem>
                    </asp:RadioButtonList>
                </div>
            </div>

            <div class="col-10">
                <div id="divComprasAutorizar" onscroll="saveScrollPosComprasAutorizar();" class="tablaFija" style="height: 450px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                    <asp:GridView ID="grdComprasAutorizar" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                        Width="100%" EmptyDataText="No se ha encontrado ningun registro..." runat="server" OnRowCommand="grdComprasAutorizar_RowCommand" OnRowDataBound="grdComprasAutorizar_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="# Tramite Comp.">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroTramiteCompraGRDCOMAUT" Text='<%# Eval("act_codigo_tramite_comp") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoProveedorGRDCOMAUT" Text='<%# Eval("prov_codigo") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Proveedor">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombreProveedorGRDCOMAUT" Text='<%# Eval("prov_nombres_razon_soc") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Valor" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblValorGRDCOMAUT" Text='<%# Eval("valor") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Observaciones">
                                <ItemTemplate>
                                    <asp:Label ID="lblObservacionesGRDCOMAUT" Text='<%# Eval("observaciones") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoUsuarioIngresaGRDCOMAUT" Text='<%# Eval("codigo_usuario") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Usuario Ingresa">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombreUsuarioIngresaGRDCOMAUT" Text='<%# Eval("nombres_usuario_ingresa") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha Ingre.">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaIngresoGRDCOMAUT" Text='<%# Eval("fecha_ingreso") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Obs.Actualiza">
                                <ItemTemplate>
                                    <asp:Label ID="lblObservacionesActualizaGRDCOMAUT" Text='<%# Eval("observaciones_actualiza") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Usu.Actualiza" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoUsuActualizaGRDCOMAUT" Text='<%# Eval("codigo_usu_actualiza") %>' runat="server"></asp:Label>
                                    <asp:Label ID="lblNombreUsuActualizaGRDCOMAUT" Text='<%# Eval("nombres_usuario_actualiza") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha Actualiza" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaActualizaGRDCOMAUT" Text='<%# Eval("fecha_actualiza") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="OBSERVACIONES">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlObservacionesGRDCOMAUT" runat="server"></asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ESTADOS">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlEstadosGRDCOMAUT" AppendDataBoundItems="true" runat="server"></asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelec" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelec_CheckedChanged" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:ButtonField CommandName="proforma" Text="Proforma" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <div class="col-10 flex flex-just-center">
                <div class="col-2 caja">
                    <asp:Button ID="btnActualizar" runat="server" CssClass="col-10" Text="Actualizar" OnClick="btnActualizar_Click" />
                </div>
            </div>
            <!--CARGA LA DOCUMENTOLOGIA-->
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
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
