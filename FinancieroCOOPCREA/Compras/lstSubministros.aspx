<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="lstSubministros.aspx.cs" Inherits="Compras_lstCompras" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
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

        function mostrarMensaje() {
            window.parent.document.getElementById('btnOkay11').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel11').click();
        }
        function CargarDatos() {
            if (document.getElementById('<%=txtCodProd.ClientID %>').value != '')
                __doPostBack("<%= cmdCargarProducto.UniqueID %>", "");
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function CostoUnitario() {
            __doPostBack("<%= btnCalcularCostoUni.UniqueID %>", "");
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager2" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDetalle();
            setScrollPosSuministros();
        }

        //************************************************************************************
        function saveScrollPostDetalle() {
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
        //************************************************************************************

        //************************************************************************************
        function saveScrollPostSuministros() {
            try {
                document.getElementById("<%=scrollPosSuministros.ClientID%>").value = document.getElementById("divSuministro").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosSuministros() {
            try {
                document.getElementById("divSuministro").scrollTop = document.getElementById("<%=scrollPosSuministros.ClientID%>").value;
            }
            catch (ex1) { };
        }
        
    </script>
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <input type="hidden" id="scrollPosSuministros" name="scrollPosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-7">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>SUMINISTROS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div id="cho" class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-4 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-2">
                                    <asp:Label ID="Label1" runat="server" Text="Cod.Docu.:"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtCodDoc" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>

                                <div class="col-2">
                                    <asp:Label ID="Label5" runat="server" Text="Estado:"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtEstado" runat="server" CssClass="col-9" ReadOnly="True"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label2" runat="server" Text="Tipo Documento:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtTipoDoc" runat="server" ReadOnly="True" CssClass="col-2">02</asp:TextBox>
                                    <asp:TextBox ID="txtNomTipoDoc" runat="server" ReadOnly="True" CssClass="col-7">Ingreso de Bodega</asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label3" runat="server" Text="Fecha:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtFecha" CssClass="col-3" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label4" runat="server" Text="Bodega:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCodBodega" CssClass="col-2" runat="server"></asp:TextBox>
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

                            <div style="display: none">
                                <asp:Label ID="lblCodigoDoc" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblCodProv" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblCodigoBod" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblNumFac" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblNumLinea" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblIva" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblAsumeIVA" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblValorExcentoIva" runat="server" Visible="False"></asp:Label>
                                <asp:Button ID="btnCalcularCostoUni" OnClick="btnCalcularCostoUni_Click" style="display:none" runat="server" Text="Button" />
                            </div>
                        </div>

                        <div class="col-6 caja">
                            <div id="divSuministro" onscroll="saveScrollPostSuministros();" class="col-10 tablaFija" style="overflow-y: scroll; height: 200px">
                                <asp:GridView ID="grdSuministros" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                    Width="100%" EmptyDataText="No hay datos..." runat="server">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Codigo Trami.Comp.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoTramiteCompraSumiGRDSUM" Text='<%# Eval("sum_cod_tramite_comp") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProductoGRDSUM" Text='<%# Eval("prod_codigo") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Suministro">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionProductoGRDSUM" Text='<%# Eval("prod_descripcion") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cantidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCantidadProductoGRDSUM" Text='<%# Eval("cantidad") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Subt.">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtSubTotalGRDSUM" OnBlur="CostoUnitario();" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IVA" HeaderStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkIVAGRD" Checked="true" AutoPostBack="true" OnCheckedChanged="chkIVAGRD_CheckedChanged" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Costo.Tot.">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCostoTotalGRDSUM" OnBlur="CostoUnitario();" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Costo.Uni">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCostoUnitarioGRDSUM" Enabled="false" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSeleccionaPend" Checked="true" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="col-10 flex flex-just-end" style="margin-top: 5px">
                                <div class="col-2 flex flex-align-content-center flex-align-items-center">
                                    <asp:Label ID="Label13" runat="server" CssClass="txt-medium" Font-Bold="true" Text="TOTAL:"></asp:Label>
                                </div>
                                <div>
                                    <asp:Label ID="lblTotalSuministros" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="col-10 flex flex-just-end" style="margin-top: 5px">
                                <div class="col-2 caja flex flex-align-content-center flex-align-items-center bg-blue-horizon">
                                    <asp:LinkButton ID="lnkAgregarTodo" OnClick="lnkAgregarTodo_Click" Font-Bold="true" runat="server" CssClass="txt-small col-10 flex flex-just-center">Agregar</asp:LinkButton>
                                </div>
                                 <div class="col-2 flex flex-align-content-center flex-align-items-center flex-just-end">
                                     <asp:CheckBox ID="chkSelecTodos" AutoPostBack="true" TextAlign="Left" Text="Seleccionar todos" OnCheckedChanged="chkSelecTodos_CheckedChanged" CssClass="txt-small" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label12" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5">
                                <asp:Label ID="Label7" runat="server" Text="Producto"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCodProd" runat="server" OnBlur="CargarDatos()" CssClass="col-2"></asp:TextBox>
                                <asp:Button ID="btnBuscaSuministros" runat="server" Text="..." />
                                <asp:Label ID="lblDescripcionProd" runat="server" ReadOnly="true"></asp:Label>
                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                    OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado" TargetControlID="btnBuscaSuministros">
                                </asp:ModalPopupExtender>
                                <input id="Hidden1" type="hidden" />
                            </div>

                            <div class="col-1">
                                <asp:Label ID="Label8" runat="server" Text="Precio Uni."></asp:Label>
                                <br />
                                <asp:Label ID="lblPrecioUnitario" runat="server" ReadOnly="true"></asp:Label>
                            </div>

                            <div class="col-1">
                                <asp:Label ID="Label9" runat="server" Text="Cantidad"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCantidad" runat="server" CssClass="col-9 txt-align-right" AutoPostBack="True" OnTextChanged="txtCantidad_TextChanged"></asp:TextBox>
                            </div>

                            <div class="col-1">
                                <asp:Label ID="Label10" runat="server" Text="Valor"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtValor" runat="server" CssClass="col-9 txt-align-right" AutoPostBack="True" OnTextChanged="txtValor_TextChanged"></asp:TextBox>
                            </div>

                            <div class="col-1 caja">
                                <asp:Button ID="cmdAgregar" runat="server" OnClick="cmdAgregar_Click" CssClass="col-10" Text="Agregar" />
                            </div>

                            <div class="col-1 caja">
                                <asp:Button ID="cmdGrabar" runat="server" OnClick="cmdGrabar_Click" Text="Grabar" CssClass="col-10" />
                            </div>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divDetalle" onscroll="saveScrollPostDetalle();" class="col-10 tablaFija" style="overflow-y: scroll; height: 200px">
                            <asp:GridView ID="grdSubministros" runat="server" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" OnRowCommand="grdSubministros_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="CODIGOPROD" HeaderText="cod Prod" />
                                    <asp:BoundField DataField="DESCRIPCIONPROD" HeaderText="Producto" />
                                    <asp:BoundField DataField="CANTIDAD" HeaderText="Cantidad" />
                                    <asp:BoundField DataField="COSTOUNI" HeaderText="Costo Uni" />
                                    <asp:BoundField DataField="TOTALREG" HeaderText="Total Reg" />
                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-end" style="margin-top: 5px">
                        <div class="col-3 txt-align-right">
                            <asp:Label ID="Label11" runat="server" Text="Total de Suministros de Compra:  " CssClass="txt-medium" Font-Bold="true" Style="margin-right: 10px"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblValorGasto" runat="server" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblTotal" runat="server" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                        </div>
                    </div>
                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkay" value="Done" type="button" />
                        <input id="btnCancel" value="Cancel" type="button" />
                    </div>
                    <div id="pnlListado" style="display: none;">
                        <iframe id="frameeditexpanse" frameborder="0" src="lstProductos.aspx?textoretorno=Hidden1"
                            style="height: 500px; width: 900px;"></iframe>
                    </div>
                    <asp:Button ID="cmdCargarProducto" runat="server" OnClick="cmdCargarProducto_Click" Text="Button" Style="display: none;" />
                </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
