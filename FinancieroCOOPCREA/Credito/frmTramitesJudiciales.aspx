<%@ Page Title="Mantenimiento de Trámites Judiciales" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="frmTramitesJudiciales.aspx.cs" Inherits="Default3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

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
            setScrollPosTramites();
        }

        function saveScrollPosTramites() {
            try {
                document.getElementById("<%=scrollPosTramites.ClientID%>").value = document.getElementById("divTramites").scrollTop;
            }
            catch (ex) { };
        }

        function setScrollPosTramites() {
            try {
                document.getElementById("divTramites").scrollTop = document.getElementById("<%=scrollPosTramites.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosTramites" name="scrollPosTramites" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Mantenimiento de Trámites Judiciales" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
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
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                    </div>
                </div>
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Código:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigo" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Nombre:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Nombre"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtNomBus" runat="server" CssClass="col-10"></asp:TextBox>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="cmdBuscar" runat="server" CssClass="col-10 caja" OnClick="cmdBuscar_Click" Text="Buscar" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <div id="divTramites" onscroll="saveScrollPosTramites();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                            <asp:GridView ID="grdCostoJudiciales" runat="server" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdCostoJudiciales_RowCommand" Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigo" runat="server" Text='<%# Eval("cod_tramite") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="50px" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="nombretramite" HeaderText="Nombre" />
                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                        <ItemStyle Width="50px" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

