<%@ Page Language="C#" AutoEventWireup="true" Title="Definición de pantallas para transacciones y otras transacciones" MasterPageFile="~/principal.master" CodeFile="ConfigPantallasTransaOT.aspx.cs" Inherits="configuraciones_ConfigPantallasTransaOT" UICulture="es" Culture="es-MX" %>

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
            setScrollPosDisponible();
            setScrollPosElegidos();
            setScrollPosTransaccionesOT();
            setScrollPosPosConceptosOT();
            setScrollPosPosDisponibleOT();
            setScrollPosPosElegidosOT();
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
        function saveScrollPosDisponible() {
            try {
                document.getElementById("<%=scrollPosDisponible.ClientID%>").value = document.getElementById("divScrollDisponible").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDisponible() {
            try {
                document.getElementById("divScrollDisponible").scrollTop = document.getElementById("<%=scrollPosDisponible.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosElegidos() {
            try {
                document.getElementById("<%=scrollPosElegidos.ClientID%>").value = document.getElementById("divScrollElegidos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosElegidos() {
            try {
                document.getElementById("divScrollElegidos").scrollTop = document.getElementById("<%=scrollPosElegidos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosTransaccionesOT() {
            try {
                document.getElementById("<%=scrollPosTransaccionesOT.ClientID%>").value = document.getElementById("divScrollTransaccionesOT").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosTransaccionesOT() {
            try {
                document.getElementById("divScrollTransaccionesOT").scrollTop = document.getElementById("<%=scrollPosTransaccionesOT.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosConceptosOT() {
            try {
                document.getElementById("<%=scrollPosPosConceptosOT.ClientID%>").value = document.getElementById("divScrollPosConceptosOT").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPosConceptosOT() {
            try {
                document.getElementById("divScrollPosConceptosOT").scrollTop = document.getElementById("<%=scrollPosPosConceptosOT.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosDisponibleOT() {
            try {
                document.getElementById("<%=scrollPosPosDisponibleOT.ClientID%>").value = document.getElementById("divScrollPosDisponibleOT").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPosDisponibleOT() {
            try {
                document.getElementById("divScrollPosDisponibleOT").scrollTop = document.getElementById("<%=scrollPosPosDisponibleOT.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosElegidosOT() {
            try {
                document.getElementById("<%=scrollPosPosElegidosOT.ClientID%>").value = document.getElementById("divScrollPosElegidosOT").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPosElegidosOT() {
            try {
                document.getElementById("divScrollPosElegidosOT").scrollTop = document.getElementById("<%=scrollPosPosElegidosOT.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosProductos" name="scrollPosProductos" value="0" runat="server" />
    <input type="hidden" id="scrollPosTransacciones" name="scrollPosTransacciones" value="0" runat="server" />
    <input type="hidden" id="scrollPosConcepto" name="scrollPosConcepto" value="0" runat="server" />
    <input type="hidden" id="scrollPosDisponible" name="scrollPosDisponible" value="0" runat="server" />
    <input type="hidden" id="scrollPosElegidos" name="scrollPosElegidos" value="0" runat="server" />
    <input type="hidden" id="scrollPosTransaccionesOT" name="scrollPosTransaccionesOT" value="0" runat="server" />
    <input type="hidden" id="scrollPosPosConceptosOT" name="scrollPosPosConceptosOT" value="0" runat="server" />
    <input type="hidden" id="scrollPosPosDisponibleOT" name="scrollPosPosDisponibleOT" value="0" runat="server" />
    <input type="hidden" id="scrollPosPosElegidosOT" name="scrollPosPosElegidosOT" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Definición de pantallas para transacciones y otras transacciones" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" runat="server" Height="550px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="CONFIGURACIÓN DE PANTALLAS DE TRANSACCIONES">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-3 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label10" runat="server" Text="Productos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div id="divScrollProductos" onscroll="saveScrollPosProductos();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdProductos" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay Datos..." OnSelectedIndexChanged="grdProductos_SelectedIndexChanged">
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
                            <div class="col-3 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label11" runat="server" Text="Transacciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <legend class="etiquetaCabeceraFormulario"></legend>
                                <div id="divScrollTransacciones" onscroll="saveScrollPosTransacciones();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdTransacciones" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" OnSelectedIndexChanged="grdTransacciones_SelectedIndexChanged" EmptyDataText="No hay Datos...">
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
                            <div class="col-4 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label12" runat="server" Text="Conceptos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div id="divScrollConcepto" onscroll="saveScrollPosConcepto();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdConcepto" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" EmptyDataText="No hay Datos..." OnSelectedIndexChanged="grdConcepto_SelectedIndexChanged">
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

                            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                                <div class="col-5 caja">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label13" runat="server" Text="Campos Disponibles" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <asp:CheckBox ID="chkSelecTodoCamDis" runat="server" AutoPostBack="True" CssClass="txt-small" Text="Selccionar todo" OnCheckedChanged="chkSelecTodoCamDis_CheckedChanged" />
                                    <div id="divScrollDisponible" onscroll="saveScrollPosDisponible();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdCamposDisponibles" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" EmptyDataText="No hay Campos Disponibles...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="C.E.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodEmpresaGRDCAMPDIS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Campo.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodCampoGRDCAMPDIS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CAMPO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nom.Campo.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNomCampoGRDCAMPDIS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_CAMPO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Desglose">
                                                    <ItemTemplate>
                                                        <asp:DropDownList ID="ddlCodDesgloseGRDCAMPDIS" AutoPostBack="true" runat="server" AppendDataBoundItems="true" CssClass="configuracionControles">
                                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregar_Click" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-5 caja">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label14" runat="server" Text="Campos Elegidos para la Pantalla" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <asp:CheckBox ID="chkSelecTodoCampELe" runat="server" AutoPostBack="True" CssClass="txt-small" OnCheckedChanged="chkSelecTodoCampELe_CheckedChanged" Text="Seleccionar todo" />
                                    <div id="divScrollElegidos" onscroll="saveScrollPosElegidos();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdCamposElegidos" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" EmptyDataText="No hay Campos Elegidos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSeleccionaCampEle" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaCampEle_CheckedChanged" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="C.E.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodEmpresaGRDCAMPELE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="C.A.F." Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodActFinanGRDCAMPELE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_ACT_FINANCIERA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="C.T." Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodTransaGRDCAMPELE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="C.P." Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodProdGRDCAMPELE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Campo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodCampoGRDCAMPELE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CAMPO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nom.Campo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNomCampoGRDCAMPELE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_CAMPO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Desglose">
                                                    <ItemTemplate>
                                                        <asp:DropDownList ID="ddlCodDesgloseGRDCAMPELE" runat="server">
                                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                                            <asp:ListItem Value="N">NO</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="C.M." Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodMonedaGRDCAMPELE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="C.T.C." Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodTipCliGRDCAMPELE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TIPO_CLI") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="C.C." Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodConceptoGRDCAMPELE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                                        </div>
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="col-10" OnClick="btnActualizar_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div style="display: none">
                            <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="Label28" runat="server" Text="Moneda : "></asp:Label>
                            <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True"></asp:DropDownList>
                            <asp:Label ID="lblCodProducto" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblCodTransa" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblCodConcepto" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="CONFIGURACIÓN DE PANTALLAS DE OTRAS TRANSACCIONES">
                    <ContentTemplate>
                        <div class="col-109 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label2" runat="server" Text="Transacciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div id="divScrollTransaccionesOT" onscroll="saveScrollPosTransaccionesOT();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdOtrasTransacciones" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" OnSelectedIndexChanged="grdOtrasTransacciones_SelectedIndexChanged" EmptyDataText="No hay Registro de Transacciones...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cod. Transac.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodOtrTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OT_TRANSACCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Desc. Transac.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescOtrTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="D/C">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDebCredGRDOTRTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEB_CRE") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                        </Columns>
                                        <SelectedRowStyle BackColor="Yellow" />
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label3" runat="server" Text="Conceptos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div id="divScrollConceptosOT" onscroll="saveScrollPosConceptosOT();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdOtrasTransaConceptos" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" EmptyDataText="No hay Registro de Conceptos..." OnSelectedIndexChanged="grdOtrasTransaConceptos_SelectedIndexChanged">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cod. Concepto">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO_OT") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Desc. Concepto.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Afecta Caja">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAfecCajaOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"AFECTA_CAJA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Contabiliza">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblContaOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CONTABILIZA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />

                                        </Columns>
                                        <SelectedRowStyle BackColor="Yellow" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label4" runat="server" Text="Campos Disponibles" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <asp:CheckBox ID="chkSelectTodoCamDisOT" runat="server" AutoPostBack="True" CssClass="txt-small" OnCheckedChanged="chkSelectTodoCamDisOT_CheckedChanged" Text="Seleccionar todo" />

                                <div id="divScrollposDisponibleOT" onscroll="saveScrollPosDisponibleOT();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdCamposDisOTR" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" EmptyDataText="No hay Campos Disponibles...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSeleccionaOT" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaOT_CheckedChanged" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.E.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodEmpresaGRDCAMPDISOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Campo.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodCampoGRDCAMPDISOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CAMPO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nom.Campo.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNomCampoGRDCAMPDISOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_CAMPO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Desglose">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlCodDesgloseGRDCAMPDISOT" AutoPostBack="true" runat="server" AppendDataBoundItems="true" CssClass="configuracionControles">
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnAgregarOT" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarOT_Click" />
                                    </div>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label5" runat="server" Text="Campos Elegidos para la Pantalla" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <asp:CheckBox ID="chkSelecTodoCamELeOT" runat="server" AutoPostBack="True" CssClass="txt-small" OnCheckedChanged="chkSelecTodoCamELeOT_CheckedChanged" Text="Seleccionar todo" />
                                <div id="divScrollposElegidosOT" onscroll="saveScrollPosElegidosOT();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdCamposELegOT" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" EmptyDataText="No hay Campos Elegidos...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSeleccionaCampEleOT" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaCampEleOT_CheckedChanged" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.E.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodEmpresaGRDCAMPELEOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.M." Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodMonedaGRDCAMPELEOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.OT." Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodTransaGRDCAMPELEOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OT_TRANSACCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.C.OT." Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodConceptoGRDCAMPELEOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO_OT") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Campo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodCampoGRDCAMPELEOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CAMPO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nom.Campo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNomCampoGRDCAMPELEOT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_CAMPO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Desglose">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlCodDesgloseGRDCAMPELEOT" runat="server">
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnEliminarOT" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminarOT_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnActualizarOT" runat="server" Text="Actualizar" CssClass="col-10" OnClick="btnActualizarOT_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblCodOtrTransa" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblConceptoOT" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblAccionOT" runat="server" Visible="False"></asp:Label>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
