<%@ Page Language="C#" AutoEventWireup="true" Title="Mantanimiento de Grupos y Bienes" MasterPageFile="~/principal.master" CodeFile="MantenimientoGruposBienes.aspx.cs" Inherits="ActivosFijos_MantenimientoCargos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
     <script languaje="javascript" type="text/javascript">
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
            setScrollPosBienes();
        }

        function saveScrollPosBienes() {
            try {
                document.getElementById("<%=scrollPosBienes.ClientID%>").value = document.getElementById("divBienes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienes() {
            try {
                document.getElementById("divBienes").scrollTop = document.getElementById("<%=scrollPosBienes.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosBienes" name="scrollPosUsuarios" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Mantenimiento de Grupos y Bienes" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Ingreso de Datos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3COd" runat="server" Text="Código: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtGBCod" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:Label ID="lblNew" runat="server" Text="New"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDesGB" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Cuenta Contable:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCueCont" runat="server" CssClass="col-2"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Tipo Vida Util:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlTipoVidaUtil" CssClass="col-2" runat="server">
                                <asp:ListItem Selected="True" Value="A" Text="Años"></asp:ListItem>
                                <asp:ListItem Value="M" Text="Meses"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Vida Util:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtVidaUtil" runat="server" CssClass="col-2"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" CssClass="col-10" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label6" runat="server" Text="Listado de Bienes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divBienes" onscroll="saveScrollPosBienes();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdGB" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                AutoGenerateColumns="False" Width="100%" OnRowCommand="grdGB_RowCommand" EmptyDataText="No hay Datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGbCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"GB_CODIGO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripcion">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGbDescripcionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"GB_DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cta. Contable">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGbCtaContableGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUE_CODIGO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Vida Util">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGbVidaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VIDA_UTIL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Tip.Vida Util">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoVidaUtilGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_VIDA_UTIL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                        <ItemStyle ForeColor="Red" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
            <div style="display: none">
                <asp:Label ID="lblSolicitud" runat="server" Visible="False"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
