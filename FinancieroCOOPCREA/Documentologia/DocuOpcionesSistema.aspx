<%@ Page Language="C#" Title="Asignación de Documentologia a Opciones del Sistema" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="DocuOpcionesSistema.aspx.cs" Inherits="Documentologia_DocuOpcionesSistema" UICulture="es" Culture="es-MX" %>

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
        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
               document.getElementById("<%=scrollPos.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label6" runat="server" Text="ASIGNACIÓN DE DOCUMENTOLOGIA A OPCIONES DEL SISTEMA" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>

                <div class="col-10 flex flex-wrap">
                    <div class="col-5 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label7" runat="server" Text="Ingreso de Documentos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-10" style="margin-top:5px">
                            <div class="col-10 tablaFija" id="divScroll" onscroll="saveScrollPos();" style="height: 240px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                <asp:GridView ID="grdOpciones" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No hay Opciones..." OnRowCommand="grdOpciones_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Grupo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGrupoPrinGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"GRUPO_PRINCIPAL") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Código Opción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodOpGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OPCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Pertenece" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPerteneceGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PERTENECE_A") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Orden" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOrdenGRDOP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ORDEN") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Código Opción: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:Label ID="lblCodigoOpcion" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label3" runat="server" Text="Descripción Opción: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtDescripOpcion" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label1" runat="server" Text="Cod.SubOpción: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodSubOpcion" runat="server" CssClass="col-3"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="DescripSubOpción: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtDescripSubOpcion" runat="server" CssClass="col-3"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                            </div>
                        </div>
                    </div>
                    <div class="col-5 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label54" runat="server" Text="Busqueda de Documentos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Tipo Busqueda: "></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:DropDownList ID="ddlTipoBusqueda" runat="server">
                                    <asp:ListItem Value="DO">Descripción Opción</asp:ListItem>
                                    <asp:ListItem Value="DS">Descripción Subopción</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-3">
                                <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>

                            <div class="col-2 caja">
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                            </div>
                        </div>

                        <div class="col-10">
                            <div class="col-10 tablaFija" id="divScroll1" onscroll="saveScrollPos();" style="height: 340px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                <asp:GridView ID="grdListaDocuOpSistema" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" OnRowCommand="grdListaDocuOpSistema_RowCommand" EmptyDataText="No existe registro de Documentos del Sisitema...">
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
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
