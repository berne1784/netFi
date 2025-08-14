<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="MantProdCreditos.aspx.cs" Inherits="configuraciones_MantProdCreditos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControlsPopup/OKMessageBoxPopup.ascx" TagName="OKMessageBoxPopup" TagPrefix="uc1" %>

<%@ Register Src="~/UserControlsPopup/SINOMessageBoxPopup.ascx" TagName="SINOMessageBoxPopup" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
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

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosProductos();
        }

        function saveScrollPosProductos() {
            try {
                document.getElementById("<%=scrollPosProductos.ClientID%>").value = document.getElementById("divScrollProductos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosProductos() {
            try {
                document.getElementById("divScrollProductos").scrollTop = document.getElementById("<%=scrollPosProductos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosProductos" name="scrollPosProductos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBoxPopup ID="OKMessageBoxPopup1" runat="server" />
            <uc2:SINOMessageBoxPopup ID="SINOMessageBoxPopup1" runat="server" />

            <div class="modal-container col-6">
                <div class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>MANTENIMIENTO DE PRODUCTOS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label1" runat="server" Text="Ingreso de Datos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <div class="col-8 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label15" runat="server" Text="Codigo : "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCodProdColocaciones" runat="server" CssClass="col-2"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtCodProdColocaciones_FilteredTextBoxExtender" FilterType="Numbers"
                                        runat="server" TargetControlID="txtCodProdColocaciones" Enabled="True">
                                    </asp:FilteredTextBoxExtender>

                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label16" runat="server" Text="Descripción : "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDesProdColocaciones" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">

                                    <asp:Label ID="Label29" runat="server" Text="Grupo: "></asp:Label>

                                </div>
                                <div class="col-8">

                                    <asp:TextBox ID="txtCodGrupo" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txtCodGrupo_FilteredTextBoxExtender1" FilterType="Numbers"
                                        runat="server" TargetControlID="txtCodGrupo" Enabled="True">
                                    </asp:FilteredTextBoxExtender>
                                    <asp:DropDownList ID="ddlGrupSegmentos" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlGrupSegmentos_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="lblEstadoProd" runat="server" Text="Estado: "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:DropDownList ID="ddlEstado" CssClass="col-2" runat="server" AutoPostBack="True">
                                        <asp:ListItem Value="A">Activo</asp:ListItem>
                                        <asp:ListItem Value="I">Inactivo</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>

                        <div class="col-2 caja">
                            <div class="col-10 caja">
                                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                            </div>

                            <div class="col-10 caja">
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                            </div>

                            <div class="col-10 caja">
                                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" CssClass="col-10" />
                            </div>
                            <div style="display: none">
                                <asp:Label ID="lblSolicitud" runat="server" Visible="False"></asp:Label>

                                <asp:Label ID="lblActElimina" runat="server" Visible="False"></asp:Label>

                                <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top:5px">
                        <asp:Label ID="Label2" runat="server" Text="LISTA DE PRODUCTOS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div id="divScrollProductos" onscroll="saveScrollPosProductos();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdProductos" Width="100%" ForeColor="Black" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False" OnSelectedIndexChanged="grdProductos_SelectedIndexChanged">
                            <Columns>
                                <asp:TemplateField HeaderText="Codigo" ItemStyle-ForeColor="Black">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoProColocacionesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción" ItemStyle-ForeColor="Black">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesProdColocacionesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Grupo" ItemStyle-ForeColor="Black">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodGrupoProdColoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_GRUPO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Est." ItemStyle-ForeColor="Black">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />

                            </Columns>
                            <SelectedRowStyle BackColor="Yellow" />
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
