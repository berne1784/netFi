<%@ Page Language="C#" Title="Definición de Rubros para Transacciones" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="RubrosTransacciones.aspx.cs" Inherits="configuraciones_RubrosTransacciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosProductos();
            setScrollPosTransacciones();
            setScrollPosConcepto();
            setScrollPosListaRubros();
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

        /*****************************************/

        function saveScrollPosTransacciones() {
            try {
                document.getElementById("<%=scrollPosTransacciones.ClientID%>").value = document.getElementById("divScrollTransacciones").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosTransacciones() {
            try {
                document.getElementById("divScrollTransacciones").scrollTop = document.getElementById("<%=scrollPosTransacciones.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosConcepto() {
            try {
                document.getElementById("<%=scrollPosConcepto.ClientID%>").value = document.getElementById("divScrollConcepto").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosConcepto() {
            try {
                document.getElementById("divScrollConcepto").scrollTop = document.getElementById("<%=scrollPosConcepto.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosListaRubros() {
            try {
                document.getElementById("<%=scrollPosListaRubros.ClientID%>").value = document.getElementById("divScrollConcepto").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosListaRubros() {
            try {
                document.getElementById("divScrollListaRubros").scrollTop = document.getElementById("<%=scrollPosListaRubros.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosProductos" name="scrollPosProductos" value="0" runat="server" />
    <input type="hidden" id="scrollPosTransacciones" name="scrollPosTransacciones" value="0" runat="server" />
    <input type="hidden" id="scrollPosConcepto" name="scrollPosConcepto" value="0" runat="server" />
    <input type="hidden" id="scrollPosListaRubros" name="scrollPosListaRubros" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Definición de Rubros para Transacciones" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div style="display: none">
                <asp:Label ID="Label28" runat="server" Text="Moneda : "></asp:Label>
                <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True"></asp:DropDownList>
                <asp:Label ID="lblCodProducto" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodTransa" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodConcepto" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblSolicitud" runat="server" Visible="false"></asp:Label>
                <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Producto" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollProductos" onscroll="saveScrollPosProductos();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdProductos" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No hay Datos..." OnSelectedIndexChanged="grdProductos_SelectedIndexChanged">
                                <Columns>
                                    <asp:TemplateField HeaderText="C.P.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodProGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Desc. Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDesProGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Transacciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollTransacciones" onscroll="saveScrollPosTransacciones();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdTransacciones" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnSelectedIndexChanged="grdTransacciones_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="C.T.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Desc. Transa">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDesTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="D/C">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDebCredGRDTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEB_CRE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label4" runat="server" Text="Concepto" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollConcepto" onscroll="saveScrollPosConcepto();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdConcepto" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No hay Datos..." OnSelectedIndexChanged="grdConcepto_SelectedIndexChanged">
                                <Columns>
                                    <asp:TemplateField HeaderText="C.C.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodConceptoGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Desc. Concepto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescConceptoGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Visualiza">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVisualizaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VISUALIZA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Afec. Caja">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAfecCajaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"AFECTA_CAJA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Contabiliza">
                                        <ItemTemplate>
                                            <asp:Label ID="lblConatabilizaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CONTABILIZA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />

                                </Columns>
                                <SelectedRowStyle BackColor="Yellow" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label5t" runat="server" Text="Ingreso de Transacciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Cod. Rub.:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodRubro" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="lblEtiDesRub" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescRubro" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label30" runat="server" Text="Val. Rubro:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtValRubro" runat="server" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label31" runat="server" Text="Val. Porc.:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlValPorc" runat="server" AutoPostBack="True" CssClass="col-4">
                                <asp:ListItem Value="V">Valor</asp:ListItem>
                                <asp:ListItem Value="P">Porcentaje</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label16" runat="server" Text="Producto:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodProdTransa" runat="server" Enabled="False" CssClass="col-1"></asp:TextBox>
                            <asp:DropDownList ID="ddlProducto" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProducto_SelectedIndexChanged" CssClass="col-8"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label17" runat="server" Text="Transacción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodTransa" runat="server" Enabled="False" CssClass="col-1"></asp:TextBox>
                            <asp:DropDownList ID="ddlTransacciones" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTransacciones_SelectedIndexChanged" CssClass="col-8"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label18" runat="server" Text="Concepto:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodConcepto" runat="server" Enabled="False" CssClass="col-1"></asp:TextBox>
                            <asp:DropDownList ID="ddlConceptos" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlConceptos_SelectedIndexChanged" CssClass="col-8"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label34" runat="server" Text="Tipo I/E:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlTipoIngEgre" runat="server" AutoPostBack="True" CssClass="col-4">
                                <asp:ListItem Value="I">Ingreso</asp:ListItem>
                                <asp:ListItem Value="E">Egreso</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label35" runat="server" Text="Socio/Cont.:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlSocioConta" runat="server" AutoPostBack="True" CssClass="col-4">
                                <asp:ListItem Value="S">Socio</asp:ListItem>
                                <asp:ListItem Value="C">Contable</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <asp:Label ID="Label36" runat="server" Text="CONTABLE= no genera transaccion solo realiza parte contable"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                        </div>
                    </div>
                </div>

                <div class="col-7 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                        <asp:Label ID="Label6" runat="server" Text="Lista de Rubros para Transacciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div id="divScrollListaRubros" onscroll="saveScrollPosListaRubros();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdRubrosTransa" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay Datos..."
                            OnRowCommand="grdRubrosTransa_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="C.R.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_RUBRO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Des.Rubro.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_RUBRO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C.P.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodProdRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C.T.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodTransaGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C.C.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodConceptoRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Val.Rubro">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_RUBRO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="V/P">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValPorRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VAL_PORC_RUBRO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C.P.R.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoProdRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO_RUBRO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C.T.R.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodTransaRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION_RUBRO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C.C.T.R.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodConcepTransaRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO_TRANSA_RUBRO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="I/E">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipIngreRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_INGEGR_RUBRO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="S/C">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCliContRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CLI_CONT_RUBRO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Mod." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblModValRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MOD_VALOR_RUBRO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Regla" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodReglaRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_REGLA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C.E." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodEmpRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C.A.F." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodActFinanRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_ACT_FINANCIERA") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="C.M." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodMonedaRubroGRDRUBTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
