<%@ Page Language="C#" Title="Asignación de Documentos por Opción" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="DetalleDocumentos.aspx.cs" Inherits="Documentologia_DetalleDocumentos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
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
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
            setScrollPosLista();
        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
               document.getElementById("<%=scrollPos.ClientID%>").value;
        }

        function saveScrollPosLista() {
            document.getElementById("<%=scrollPosLista.ClientID%>").value = document.getElementById("divScrollLista").scrollTop;
        }
        function setScrollPosLista() {
            document.getElementById("divScrollLista").scrollTop = document.getElementById("<%=scrollPosLista.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosLista" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label1" runat="server" Text="ASIGNACIÓN DE DOCUMENTOS POR OPCIÓN" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>

                <div class="col-10 flex flex-wrap">
                    <div class="col-5 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label2" runat="server" Text="Ingreso de Información" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <div class="col-10 tablaFija" id="divScrollLista" onscroll="saveScrollPosLista();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                <asp:GridView ID="grdListaDocOPSIS" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnRowCommand="grdListaDocOPSIS_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Código Opción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodOpGRDDOCOPSIS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OPCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descrip.Opción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionOpcionGRDDOCOPSIS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_OPCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Código SubOpción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodSubOpGRDDOCOPSIS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUBOPCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descrip. SubOpción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDEscripSubOpGRDDOCOPSIS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_SUBOPCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="Código Opción: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:Label ID="lblCodigoOpcion" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Código Subopción: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:Label ID="lblCodigoSubOpcion" runat="server" CssClass="col-3"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label3" runat="server" Text="Código Grupo: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:DropDownList ID="ddlCodigoGrupo" runat="server" CssClass="col-4"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Código Documento: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:DropDownList ID="ddlCodigoDocumento" runat="server" CssClass="col-4"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label8" runat="server" Text="Orden: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtOrden" runat="server" CssClass="col-1"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardar" runat="server" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" Text="Guardar" CssClass="col-10 bg-high-blue" OnClick="btnGuardar_Click" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                            </div>
                        </div>
                    </div>
                    <div class="col-5 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label41" runat="server" Text="Busqueda" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Descripción: "></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnBuscar" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" runat="server" Text="Buscar" CssClass="col-10 bg-high-blue" OnClick="btnBuscar_Click" />
                            </div>
                        </div>

                        <div class="col-10">
                            <div class="tablaFija" id="divScroll" onscroll="saveScrollPos();" style="height: 266px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                <asp:GridView ID="grdDetalleDocumentos" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-high-blue bg-high-blue"
                                    AutoGenerateColumns="False" Width="100%" EmptyDataText="No se ha encontrado ningun registro..." OnRowCommand="grdDetalleDocumentos_RowCommand">
                                    <Columns>

                                        <asp:TemplateField HeaderText="Orden">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOrdenGRDDETDOC" Text='<%# Eval("ORDEN") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Opción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoOpcionGRDDETDOC" Text='<%# Eval("CODIGO_OPCION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Subopción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSubOpcionGRDDETDOC" Text='<%# Eval("CODIGO_SUBOPCION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Grupo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoGrupoGRDDETDOC" Text='<%# Eval("CODIGO_GRUPO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Des.Grupo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripGrupoGRDDETDOC" Text='<%# Eval("DESCRIPCION_GRUPO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Doc.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoDocumentoGRDDETDOC" Text='<%# Eval("CODIGO_DOCUMENTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Des.Docu">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripDocumentoGRDDETDOC" Text='<%# Eval("DESCRIPCION_DOCUMENTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="seleccionar" ItemStyle-Width="90px">
                                            <ItemStyle ForeColor="#000066" />
                                        </asp:ButtonField>

                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
