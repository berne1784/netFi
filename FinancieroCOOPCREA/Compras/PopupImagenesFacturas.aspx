<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" EnableEventValidation="false" CodeFile="PopupImagenesFacturas.aspx.cs" Inherits="Compras_PopupImagenesFacturas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">

        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }


        function mostrarMensaje(codigo) {
            window.parent.document.getElementById('hddCodDOCUPDF').value = codigo;
            window.parent.document.getElementById('btnOkayDOCUPDF').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelDOCUPDF').click();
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

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosArchivosFact();
        }

        function saveScrollPostArchivosFact() {
            try {
                document.getElementById("<%=scrollPosArchivosFact.ClientID%>").value = document.getElementById("divArchivosFact").scrollTop;
            }
            catch (ex) { };
        }

        function setScrollPosArchivosFact() {
            try {
                document.getElementById("divArchivosFact").scrollTop = document.getElementById("<%=scrollPosArchivosFact.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosArchivosFact" name="scrollPosArchivosFact" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>

            <div class="modal-container col-8">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>DOCUMENTOS DE LA FACTURA</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-5 caja">
                            <div class="col-10 flex flex-wrap flex-align-items-center" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label5" runat="server" Text="Carga de Archivos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                                <div class="col-3">
                                    <asp:Label ID="Label1" runat="server" Text="Número de Factura:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:Label ID="lblNumeroFactura" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 15px">
                                <div class="col-3">
                                    <asp:Label ID="Label2" runat="server" Text="Proveedor:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:Label ID="lblCodigoProveedor" runat="server"></asp:Label>
                                    <asp:Label ID="lblNombreProveedor" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 15px">
                                <div class="col-3">
                                    <asp:Label ID="Label6" runat="server" Text="Estado de Factura: "></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:Label ID="lblCodigoEstadoFact" runat="server"></asp:Label>
                                    <asp:Label ID="lblDescripEstadoFact" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 15px">
                                <div class="col-3">
                                    <asp:Label ID="Label3" runat="server" Text="Archivo:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:FileUpload ID="fUpLoadArchivo" runat="server" CssClass="col-9" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 15px">
                                <div class="col-3">
                                    <asp:Label ID="Label4" runat="server" Text="Observaciones:"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtObservaciones" runat="server" TextMode="MultiLine" Height="50px" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 15px">
                                <div class="col-2 caja">
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label7" runat="server" Text="Documentos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div style="display:none">
                                <asp:Label ID="lblTipoFactura" runat="server"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-align-items-center" style="margin-top: 5px">
                                <div id="divArchivosFact" onscroll="saveScrollPostArchivosFact();" class="col-10 tablaFija" style="overflow-y: scroll; height: 150px;">
                                    <asp:GridView ID="grdDocumentos" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                        Width="100%" AutoGenerateColumns="false" EmptyDataText="No se ha encontrado ningun documento..." runat="server" OnRowCommand="grdDocumentos_RowCommand"
                                        OnRowDataBound="grdDocumentos_RowDataBound">
                                        <Columns>
                                            <asp:ButtonField CommandName="ver_documento" Text="" ControlStyle-CssClass="txt-small fa fa-eye txt-big color-blue-horizon">
                                           </asp:ButtonField>

                                           <asp:ButtonField CommandName="eliminar_documento" ButtonType="Link" Text="" ItemStyle-ForeColor="#cc0000" ControlStyle-CssClass="txt-small fa fa-trash-o txt-big">
                                           </asp:ButtonField>

                                            <asp:TemplateField HeaderText="#">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoArchivoGRDDOC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_ARCHIVO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionesGRDDOC" Style="min-width:100px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"OBSERVACIONES") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Proveedor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoProveedorGRDDOC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROV_CODIGO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Num.Factura">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroFacturaGRDDOC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_FACTURA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Carga">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaCargaGRDDOC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_SISTEMA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre Archivo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreArchivoGRDDOC" Style="min-width:200px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_ARCHIVO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tip.Ach." Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoArchivoGRDDOC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_ARCHIVO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                        <div class="col-5 caja">
                            <asp:Panel ID="pnlImagen" runat="server">
                                <asp:Image ID="ImgArchivo" Height="455px" Width="100%" runat="server" />
                            </asp:Panel>
                            <asp:Panel ID="pnlPDF" runat="server">
                                <iframe id="IframePDF" runat="server" style="height: 455px;" class="col-10"></iframe>
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-10" style="display:none">
                <asp:Label ID="lblNumRegisAcrhi" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoArchivoEli" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoProvEli" runat="server"></asp:Label>
                <asp:Label ID="lblNumFacturaEli" runat="server"></asp:Label>
                <asp:Label ID="lblActivaEdicion" runat="server"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGuardar" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
