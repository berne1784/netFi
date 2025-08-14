<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="MantenimientoTransaOT.aspx.cs" Inherits="configuraciones_MantenimientoTransaOT" UICulture="es" Culture="es-MX" %>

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
            setScrollPosOTTransa();
        }

        function saveScrollPosOTTransa() {
            try {
                document.getElementById("<%=scrollPosOTTransa.ClientID%>").value = document.getElementById("divScrollOTTransa").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosOTTransa() {
            try {
                document.getElementById("divScrollOTTransa").scrollTop = document.getElementById("<%=scrollPosOTTransa.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosOTTransa" name="scrollPosOTTransa" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBoxPopup ID="OKMessageBoxPopup1" runat="server" />
            <uc2:SINOMessageBoxPopup ID="SINOMessageBoxPopup1" runat="server" />
            <div class="modal-container col-5">
                <div class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>MANTENIMIENTO DE OTRAS TRANSACCIONES</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10">
                        <div class="col-10 flex flex-wrap flex-align-items-center" style="display: none">
                            <div class="col-2">
                                <asp:Label ID="Label28" runat="server" Text="Moneda:" Visible="False"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True" Visible="False"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label1" runat="server" Text="Codigo:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtCodOtTransa" runat="server" CssClass="col-2"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtCodOtTransa_FilteredTextBoxExtender" runat="server" TargetControlID="txtCodOtTransa" FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top:5px">
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="Descripción: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:TextBox ID="txtDesOtTransa" runat="server" CssClass="col-5"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top:5px">
                            <div class="col-2">
                                <asp:Label ID="Label3" runat="server" Text="D/C:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:DropDownList ID="ddlDebCred" runat="server" CssClass="col-2">
                                    <asp:ListItem Value="D">Débito</asp:ListItem>
                                    <asp:ListItem Value="C">Crédito</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center flex-align-items-center" style="margin-top: 5px">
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

                    <div class="col-10">
                        <div class="col-10" style="margin-top:10px">
                            <asp:Label ID="Label4" runat="server" Text="LISTADO DE OTRAS TRANSACCIONES" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10" style="margin-top:5px">
                            <div id="divScrollOTTransa" onscroll="saveScrollPosOTTransa();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdOTTransacciones" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" OnSelectedIndexChanged="grdOTTransacciones_SelectedIndexChanged">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodOTTransaGRDOTTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_OT_TRANSACCION")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesOTTransaGRDOTTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="D/C">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDebCredOTTransaGRDOTTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEB_CRE")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="D.M.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesMonedaOTTransaGRDOTTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_MONEDA")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />

                                    </Columns>
                                    <SelectedRowStyle BackColor="Yellow" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                    <div style="display: none">
                        <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblElimina" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
