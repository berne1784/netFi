<%@ Page Title="Desbloqueo en Crédito el 50%" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="PermisosDesbloqCredCincuentaPorCiento.aspx.cs" Inherits="Credito_Asignacion" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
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
            setScrollPosUsuarios();
            setScrollPosUsuariosPermisos();
        }

        //************************************************************************************
        function saveScrollPosUsuarios() {
            try {
                document.getElementById("<%=scrollPosUsuarios.ClientID%>").value = document.getElementById("divUsuarios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuarios() {
            try {
                document.getElementById("divUsuarios").scrollTop = document.getElementById("<%=scrollPosUsuarios.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //************************************************************************************
        function saveScrollPosUsuariosPermisos() {
            try {
                document.getElementById("<%=scrollPosUsuariosPermisos.ClientID%>").value = document.getElementById("divUsuariosPermisos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuariosPermisos() {
            try {
                document.getElementById("divUsuariosPermisos").scrollTop = document.getElementById("<%=scrollPosUsuariosPermisos.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosUsuarios" name="scrollPosUsuarios" value="0" runat="server" />
    <input type="hidden" id="scrollPosUsuariosPermisos" name="scrollPosUsuarios" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="DESBLOQUEO EN CREDITOS EL 50%" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10 txt-align-left" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Usuarios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divUsuarios" onscroll="saveScrollPosUsuarios();" class="col-10 tablaFija" style="overflow-y: scroll; height: 400px">
                            <asp:GridView ID="grdUsuarios" runat="server" Style="margin-left: 0px"
                                AutoGenerateColumns="False" GridLines="Vertical" Width="100%"
                                CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                OnSelectedIndexChanged="grdUsuarios_SelectedIndexChanged" EmptyDataText="No Hay Datos...">
                                <Columns>
                                    <asp:BoundField DataField="CODIGO_USUARIO" HeaderText="CODIGO">
                                        <HeaderStyle HorizontalAlign="Justify" Height="10px" Width="25PX" />
                                        <ItemStyle HorizontalAlign="Justify" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="NOMBRES" HeaderText="NOMBRES">
                                        <HeaderStyle HorizontalAlign="Justify" />
                                        <ItemStyle HorizontalAlign="Justify" />
                                    </asp:BoundField>
                                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar"></asp:CommandField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10 txt-align-left" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label4" runat="server" Text="Usuarios con Permisos para Creditos que no han Cancelado el 50%" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                        <div class="col-1">
                            <asp:Label ID="Label3" runat="server" Text="Codigo:" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblCodUsuario" runat="server" CssClass="txt-medium" Font-Bold="true" ForeColor="#000066"></asp:Label>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Nombre:" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:Label ID="lblNombres" runat="server" CssClass="txt-medium" Font-Bold="true" ForeColor="#000066"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" CssClass="col-10" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divUsuariosPermisos" onscroll="saveScrollPosUsuariosPermisos();" class="col-10 tablaFija" style="overflow-y: scroll; height: 320px">
                            <asp:GridView ID="grdAsignacion" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                OnSelectedIndexChanged="grdAsignacion_SelectedIndexChanged" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                EmptyDataText="No Hay Datos...">
                                <Columns>

                                    <asp:TemplateField HeaderText="CODIGO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="NOMBRES">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombresGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_USUARIO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar"></asp:CommandField>

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblGrdEstado" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblGrilla" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblMensaje" runat="server" Visible="False"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
