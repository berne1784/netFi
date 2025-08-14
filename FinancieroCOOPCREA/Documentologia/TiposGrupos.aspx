<%@ Page Language="C#" Title="Tipo de Grupos" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="TiposGrupos.aspx.cs" Inherits="Documentologia_TiposGrupos" UICulture="es" Culture="es-MX" %>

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
                    <asp:Label ID="Label1" runat="server" Text="INGRESO DE GRUPOS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                </div>

                <div class="col-10 flex flex-wrap">
                    <div class="col-5 caja">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-content-center">
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="Código:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodigo" runat="server" CssClass="col-2"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label3" runat="server" Text="Descripción: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-content-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Orden Presentación: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtOrdenPresentacion" runat="server" CssClass="col-2"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtOrdenPresentacion_FilteredTextBoxExtender" runat="server" TargetControlID="txtOrdenPresentacion" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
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
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Descripción: "></asp:Label>
                            </div>

                            <div class="col-3">
                                <asp:TextBox ID="txtFiltro" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>

                            <div class="col-2 caja">
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="col-10 bg-high-blue" OnClick="btnBuscar_Click" />
                            </div>
                        </div>

                        <div class="col-10">
                            <div class="col-10 tablaFija" id="divScroll" onscroll="saveScrollPos();" style="height: 340px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                <asp:GridView ID="grdTiposGrupos" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" 
                                    AutoGenerateColumns="False" OnRowCommand="grdTiposGrupos_RowCommand" Width="100%" EmptyDataText="No existe registro de Grupos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Código">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoGRDTIPGRUP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_GRUPO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionGRDTIPGRUP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Orden">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOrdenGRDTIPGRUP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ORDEN") %>'></asp:Label>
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
