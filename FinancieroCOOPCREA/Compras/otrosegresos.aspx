<%@ Page Title="Otros Egresos" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="otrosegresos.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function NewExpanseOkay() {
            document.getElementById('<%=txtCodProd.ClientID %>').value = document.getElementById('Hidden1').value;
            CargarDatos();
        }
        function Cancelar() {
            document.getElementById('<%=txtCodProd.ClientID %>').value = "";
            __doPostBack("<%= cmdCargarProducto.UniqueID %>", "");
        }

        function CargarDatos() {
            if (document.getElementById('<%=txtCodProd.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarProducto.UniqueID %>", "");
        }


        function NewExpanseOkayBR() {
            document.getElementById('<%=txtCodDoc.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            document.getElementById('<%=txtTipoDoc.ClientID %>').value = window.parent.document.getElementById('Hiddentd').value;
            __doPostBack("<%= btnCargarDatos.UniqueID %>", "");
        }


        function Cancelar() {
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
            setScrollPosDetalle();
        }

        function saveScrollPosDetalle() {
            try {
                document.getElementById("<%=scrollPosDetalle.ClientID%>").value = document.getElementById("divDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalle() {
            try {
                document.getElementById("divDetalle").scrollTop = document.getElementById("<%=scrollPosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Otros Egresos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap"> 
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label14" runat="server" Text="Datos del Egreso" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="# de Egreso:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtCodDoc" runat="server" BackColor="#FFFF66" CssClass="col-9" Font-Bold="True" ForeColor="#0000CC"></asp:TextBox>
                            <asp:Button ID="btnCargarDatos" runat="server" Text="Button" style="display:none" OnClick="btnCargarDatos_Click" />
                            <input id="Hiddeni" type="hidden" />
                            <input id="Hiddentd" type="hidden" />
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Estado:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtEstado" runat="server" ReadOnly="True" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Tipo Documento:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtTipoDoc" runat="server" AutoPostBack="True" OnTextChanged="txtTipoDoc_TextChanged" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="cmbTipoDocumentos" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="cmbTipoDocumentos_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:Label ID="lblMenTipoDocumento" runat="server" ForeColor="#FF6600"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Fecha:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <cc1:DatePicker ID="txtFecha" Width="80px" runat="server" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Sucursal:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSucursal" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlSucursales" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Motivo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtMotivo" runat="server" Height="50px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="col-6 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label13" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-4">
                            <asp:Label ID="Label8" runat="server" Text="Producto"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodProd" runat="server" OnBlur="CargarDatos()" CssClass="col-2"></asp:TextBox>
                            <asp:Button ID="btnBuscaProductos" runat="server" Text="..." />
                            <asp:Label ID="lblDescripcionProd" runat="server" ReadOnly="true"></asp:Label>
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel"
                                Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado"
                                TargetControlID="btnBuscaProductos">
                            </asp:ModalPopupExtender>
                            <input id="Hidden1" type="hidden" />
                            <asp:Button ID="cmdCargarProducto" runat="server" OnClick="cmdCargarProducto_Click" Text="Button" Style="display: none" />
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label9" runat="server" Text="Precio Uni."></asp:Label>
                            <br />
                            <asp:TextBox ID="txtPrecioUnitario" runat="server" AutoPostBack="True" OnTextChanged="txtPrecioUnitario_TextChanged" CssClass="col-9 txt-align-right"></asp:TextBox>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label10" runat="server" Text="Iva"></asp:Label>
                            <br />
                            <asp:CheckBox ID="chkIva" runat="server" />
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label11" runat="server" Text="Cantidad"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCantidad" runat="server" CssClass="col-9 txt-align-right" AutoPostBack="True" OnTextChanged="txtCantidad_TextChanged"></asp:TextBox>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label12" runat="server" Text="Valor"></asp:Label>
                            <br />
                            <asp:Label ID="lblValor" runat="server"></asp:Label>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="cmdAgregar" runat="server" CssClass="col-10" OnClick="cmdAgregar_Click" Text="Agregar" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdDetalle" runat="server" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" OnRowCommand="grdDetalle_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod.Prod.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProductoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGOPRODUCTO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProductoGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PRODUCTO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CANTIDAD")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="IVA">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIvaGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "IVA")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Pre.Uni.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPrecioUnitarioGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PRECIOUNITARIO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Egresos">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalUnitarioGRDDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TOTALUNITARIO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="eliminar" ControlStyle-ForeColor="#800000" Text="Eliminar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-s-between" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Label ID="Label15" CssClass="col-10 flex flex-just-center" Style="border-bottom: 1px solid #c2c2c2" runat="server" Text="Total Con IVA"></asp:Label>
                            <br />
                            <asp:Label ID="lblTotalIva" CssClass="col-10 flex flex-just-center txt-medium" ForeColor="#000066" Font-Bold="true" runat="server"></asp:Label>
                        </div>

                        <div class="col-2 caja">
                            <asp:Label ID="Label16" CssClass="col-10 flex flex-just-center" Style="border-bottom: 1px solid #c2c2c2" runat="server" Text="Total Sin IVA"></asp:Label>
                            <br />
                            <asp:Label ID="lblTotalSinIva" CssClass="col-10 flex flex-just-center txt-medium" ForeColor="#000066" Font-Bold="true" runat="server"></asp:Label>
                        </div>

                        <div class="col-2 caja">
                            <asp:Label ID="Label17" CssClass="col-10 flex flex-just-center" Style="border-bottom: 1px solid #c2c2c2" runat="server" Text="% IVA"></asp:Label>
                            <br />
                            <asp:Label ID="lblProcentajeIva" CssClass="col-10 flex flex-just-center txt-medium" ForeColor="#000066" Font-Bold="true" runat="server" Text="12"></asp:Label>
                        </div>

                        <div class="col-2 caja">
                            <asp:Label ID="Label18" CssClass="col-10 flex flex-just-center" Style="border-bottom: 1px solid #c2c2c2" runat="server" Text="Valor IVA"></asp:Label>
                            <br />
                            <asp:Label ID="lblValorIva" CssClass="col-10 flex flex-just-center txt-medium" ForeColor="#000066" Font-Bold="true" runat="server"></asp:Label>
                        </div>

                        <div class="col-2 caja">
                            <asp:Label ID="Label19" CssClass="col-10 flex flex-just-center" Style="border-bottom: 1px solid #c2c2c2" runat="server" Text="Total Egresos"></asp:Label>
                            <br />
                            <asp:Label ID="lblTotalIngresos" CssClass="col-10 flex flex-just-center txt-medium" ForeColor="#000066" Font-Bold="true" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>

                <div class="col-1 caja">
                    <div class="co-10 caja">
                        <asp:Button ID="Nuevo" runat="server" OnClick="cmdNuevo" Text="Nuevo" CssClass="col-10" />
                    </div>
                    <div class="co-10 caja">
                        <asp:Button ID="cmdGrabar" runat="server" OnClick="cmdGrabar_Click" Text="Grabar" CssClass="col-10" />
                    </div>
                    <div class="co-10 caja">
                        <asp:Button ID="cmdbuscar" runat="server" OnClick="cmdBuscar" Text="Buscar" CssClass="col-10" />
                    </div>
                    <div class="co-10 caja">
                        <asp:Button ID="btnImprimir" runat="server" OnClick="cmdImprimir" Text="Imprimir" CssClass="col-10" />
                    </div>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="pnlListado" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="lstProductos.aspx?textoretorno=Hidden1" style="height: 500px; width: 900px;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton2" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelBR" Drag="true"
                OkControlID="btnOkayBR" PopupControlID="pnlBuscaOtrosEgresos"
                TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayBR" value="Done" type="button" />
                <input id="btnCancelBR" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscaOtrosEgresos" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimir"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

