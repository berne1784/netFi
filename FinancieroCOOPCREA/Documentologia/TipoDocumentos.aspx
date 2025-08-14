<%@ Page Language="C#" Title="Tipo de Documentos" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="TipoDocumentos.aspx.cs" Inherits="Documentologia_TipoDocumentos" UICulture="es" Culture="es-MX" %>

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
                    <asp:Label ID="Label1" runat="server" Text="MANTENIMIENTO TIPOS DOCUMENTOS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                </div>

                <div class="col-10 flex flex-wrap">
                    <div class="col-5 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label6" runat="server" Text="Ingreso de Información" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 10px">
                            <div class="col-3">
                                <asp:Label ID="Label2" runat="server" Text="Nro. Documento: " Font-Bold="True" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:Label ID="lblNumeroDocumento" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" CssClass="txt-medium" ForeColor="#000066"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label4" runat="server" Text="Descripción: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label5" runat="server" Text="Días Validez: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtDiasValidez" runat="server" CssClass="col-2"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" OnClick="btnGuardar_Click" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" Width="90px" />
                            </div>
                        </div>
                    </div>
                    <div class="col-5 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label7" runat="server" Text="Listado de Documento" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-3">
                                <asp:Label ID="Label3" runat="server" Text="Tipo Busqueda"></asp:Label>
                                <br />
                                <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" CssClass="txt-small">
                                    <asp:ListItem Value="T" Selected="True">Todos</asp:ListItem>
                                    <asp:ListItem Value="D">Por Descripción</asp:ListItem>
                                    <asp:ListItem Value="C">Por Nro. Documento</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>

                            <div class="col-3">
                                <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>

                            <div class="col-2 caja">
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" OnClick="btnBuscar_Click" />
                            </div>
                        </div>

                        <div class="col-10">
                            <div id="divScroll" class="col-10 tablaFija" onscroll="saveScrollPos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                <asp:GridView ID="grdDocumentos" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False" OnRowCommand="grdDocumentos_RowCommand" EmptyDataText="No se ha encontrado ningun registro...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="# Documento" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroDocumentoGRDDOC" Text='<%# Eval("CODIGO_DOCUMENTO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción" ItemStyle-Width="500px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionGRDDOC" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Días Validez" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiasValidezGRDDOC" Text='<%# Eval("DIAS_VALIDEZ_DOCU") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="seleccionar" ItemStyle-Width="90px">
                                            <ItemStyle CssClass="txt-small color-high-blue" />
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
