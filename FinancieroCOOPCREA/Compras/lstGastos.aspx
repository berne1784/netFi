<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="lstGastos.aspx.cs" Inherits="Compras_lstCompras" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = document.getElementById('Hidden1').value;
            CargarDatos();
        }
        function Cancelar() {
            document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value = "";
            __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

        function mostrarMensaje() {
            window.parent.document.getElementById('btnOkay11').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel11').click();
        }
        function CargarDatos() {
            if (document.getElementById('<%=txtNumCuentaPlan.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosGastosDetalle();
        }
        //*******
        function saveScrollPostGastosDetalle() {
            try {
                document.getElementById("<%=scrollPosGastosDetalle.ClientID%>").value = document.getElementById("divGastosDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosGastosDetalle() {
            try {
                document.getElementById("divGastosDetalle").scrollTop = document.getElementById("<%=scrollPosGastosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosGastosDetalle" name="scrollPosGastosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="modal-container col-8">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>Gastos</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div id="cho" class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-4 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label1" runat="server" Text="Ingreso de Datos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label2" runat="server" Text="Sucursal:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:DropDownList ID="cmbSucursales" runat="server" CssClass="col-5"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label3" runat="server" Text="Número de Cuenta:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtNumCuentaPlan" runat="server" OnBlur="CargarDatos()" CssClass="col-5"></asp:TextBox>
                                    <asp:Button ID="btnNuscaCuentas" runat="server" Text="..." />
                                    <asp:Label ID="lblNomCuentaPlan" ReadOnly="true" runat="server"></asp:Label>
                                    <asp:Label ID="lblTipoCuentaPlan" runat="server" Visible="False"></asp:Label>
                                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                        BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                        OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                        OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado"
                                        TargetControlID="btnNuscaCuentas">
                                    </asp:ModalPopupExtender>
                                    <input id="Hidden1" type="hidden" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label4" runat="server" Text="Valor:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtValor" runat="server" CssClass="col-3 txt-align-right"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                <div class="col-3 caja">
                                    <asp:Button ID="cmdAgregar" runat="server" Text="Agregar" OnClick="cmdAgregar_Click" CssClass="col-10" />
                                </div>
                                <div class="col-3 caja">
                                    <asp:Button ID="cmdGrabar" runat="server" OnClick="cmdGrabar_Click" Text="Grabar" CssClass="col-10" />
                                </div>
                                <div class="col-3 caja flex flex-align-content-center flex-align-items-center">
                                    <asp:LinkButton ID="lnkBienesControl" runat="server" CssClass="txt-small col-10 color-orange-hibiscus flex flex-just-center txt-align-center" OnClick="lnkBienesControl_Click">Bienes de  Control</asp:LinkButton>
                                </div>
                            </div>
                        </div>
                        <div class="col-6 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label5" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div style="margin-top: 5px">
                                <div id="divGastosDetalle" onscroll="saveScrollPostGastosDetalle();" class="col-10 tablaFija" style="overflow-y: scroll; height: 200px">
                                    <asp:GridView ID="grdGastos" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="grdGastos_RowCommand" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
                                        <Columns>
                                            <asp:BoundField DataField="CODIGOSUCURSAL" HeaderText="Cod Suc." />
                                            <asp:BoundField DataField="SUCURSAL" HeaderText="Sucursal" />
                                            <asp:BoundField DataField="CODIGOCUENTA" HeaderText="Num Cuenta" />
                                            <asp:BoundField DataField="CUENTA" HeaderText="Cuenta" />
                                            <asp:BoundField DataField="VALOR" HeaderText="Valor" />
                                            <asp:BoundField DataField="LINEA" HeaderText="Linea" />
                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap">
                                <div class="col-5 caja">
                                    <asp:Label ID="Label6" runat="server" Text="Valor Total de Gastos" ForeColor="#000000" Font-Bold="true" CssClass="txt-medium col-10 flex flex-just-center"></asp:Label>
                                    <asp:Label ID="lblValorGasto" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10 flex flex-just-center"></asp:Label>
                                </div>
                                <div class="col-5 caja">
                                    <asp:Label ID="Label7" runat="server" Text="Total Detalle" ForeColor="#000000" Font-Bold="true" CssClass="txt-medium col-10 flex flex-just-center"></asp:Label>
                                    <asp:Label ID="lblTotal" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium col-10 flex flex-just-center"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="col-10">
                            <div class="col-10 flex flex-just-end" style="margin-bottom:5px">
                                <asp:LinkButton ID="lnkOcultarBienesControl" runat="server" CssClass="txt-medium col-10 color-desire txt-align-right" Font-Bold="true" OnClick="lnkOcultarBienesControl_Click">Cerrar Bienes de Control</asp:LinkButton>
                            </div>
                            <iframe id="IframeBC" runat="server" style="height: 520px;" class="col-10"></iframe>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblCodigoDoc" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblCodProv" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblCodigoBod" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblNumFac" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblNumLinea" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblIva" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="pnlListado" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=1&codigocuenta=4&textoretorno=Hidden1"
                    style="height: 500px; width: 900px;"></iframe>
            </div>

            <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta" Style="display: none;" OnClick="cmdCargarCuenta_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
