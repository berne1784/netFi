<%@ Page Language="C#" Title="Recepción de Suministros" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SumRecepcionSuministros.aspx.cs" Inherits="Suministros_SumRecepcionSuministros" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkayS() {
            document.getElementById('<%=txtNumeroSolicitud.ClientID %>').value = window.parent.document.getElementById('HiddenS').value;
            document.getElementById('<%=txtTipoSoli.ClientID %>').value = window.parent.document.getElementById('HiddenT').value;
            __doPostBack("<%= txtNumeroSolicitud.UniqueID %>", "");
        }

        function NewExpanseOkayBR() {
            document.getElementById('<%=txtCodigoRecepcion.ClientID %>').value = window.parent.document.getElementById('HiddenBR').value;
            __doPostBack("<%= txtCodigoRecepcion.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDetalle();
        }

        function saveScrollPosDetalle() {
            try {
                document.getElementById("<%=scrollPosDetalle.ClientID%>").value = document.getElementById("divDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalle() {
            try {
                document.getElementById("divDetalle").scrollTop = document.getElementById("<%=scrollPosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Recepción de Suministros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" CssClass="col-10" OnClick="btnImprimir_Click" />
                    </div>
                </div>

                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Datos de la Recepción" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Solicitud Nro:"></asp:Label>
                        </div>
                        <div class="col-8">
                             <asp:Label ID="lblNumeroSolicitud" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-3"></asp:Label>
                            <asp:Button ID="btnBuscaSolicitud" runat="server" Text="..." OnClick="btnBuscaSolicitud_Click" />
                            <asp:TextBox ID="txtNumeroSolicitud" AutoPostBack="true" OnTextChanged="txtNumeroSolicitud_TextChanged" runat="server" style="display:none"></asp:TextBox>
                            <asp:TextBox ID="txtTipoSoli" runat="server" style="display:none"></asp:TextBox>
                            <input id="HiddenS" type="hidden" />
                            <input id="HiddenT" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Recepción Nro:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoRecepcion" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:TextBox ID="txtCodigoRecepcion" style="display:none" AutoPostBack="true" OnTextChanged="txtCodigoRecepcion_TextChanged" runat="server"></asp:TextBox>
                            <input id="HiddenBR" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Fecha:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtFecha" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Observaciones"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservaciones" TextMode="MultiLine" Height="50px" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label6" runat="server" Text="Detalle de la Recepción" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdDetalleRecepcion" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                EmptyDataText="No se ha encontrado ningun registro..." Width="100%" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProductoCodigoGRDDETRECEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PROD_CODIGO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Suministro">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProductoDescripcionGRDDETRECEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PROD_DESCRIPCION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad a Recibir" ItemStyle-BackColor="#99ff66">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadEntregarGRDDETRECEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CANTIDAD")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad Solcitada" ItemStyle-BackColor="#ffff66">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadSolicitadaGRDDETRECEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cantidad_solicita")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Costo" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCostoEntregarGRDDETRECEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COSTO_UNITARIO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <asp:LinkButton ID="LinkButton1" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelS" Drag="true"
                OkControlID="btnOkayS" PopupControlID="pnlBuscarSoli"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayS" value="Done" type="button" />
                <input id="btnCancelS" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarSoli" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton2" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelBR" Drag="true"
                OkControlID="btnOkayBR" PopupControlID="pnlBuscarRecepcion"
                TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayBR" value="Done" type="button" />
                <input id="btnCancelBR" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarRecepcion" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimir"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
