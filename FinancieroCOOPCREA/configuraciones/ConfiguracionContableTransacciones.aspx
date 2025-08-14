<%@ Page Language="C#" Title="Definición de Contabilización de Productos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ConfiguracionContableTransacciones.aspx.cs" Inherits="Configuracion_ConfiguracionContableTransacciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }


        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
             __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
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
            setScrollPosProductos();
            setScrollPosTransacciones();
            setScrollPosConcepto();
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
    </script>
    <input type="hidden" id="scrollPosProductos" name="scrollPosProductos" value="0" runat="server" />
    <input type="hidden" id="scrollPosTransacciones" name="scrollPosTransacciones" value="0" runat="server" />
    <input type="hidden" id="scrollPosConcepto" name="scrollPosConcepto" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox4" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox5" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label6" runat="server" Text="Configuración Contable de Transacciones" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">

                <div class="col-4 caja">
                    <asp:Panel ID="pnlPrincipal" runat="server">
                        <div style="display: none">
                            <asp:Label ID="Label28" runat="server" Text="Moneda : "></asp:Label>
                            <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div class="col-10 flex flex-wrap">
                            <div class="col-10">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label1" runat="server" Text="Producto" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div id="divScrollProductos" onscroll="saveScrollPosProductos();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdProducto" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                        AutoGenerateColumns="False" Width="100%" OnSelectedIndexChanged="grdProducto_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                                        <Columns>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Codigo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoProGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>

                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Producto">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProductoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "producto")%> '></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>
                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                        </Columns>
                                        <SelectedRowStyle BackColor="Yellow" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="col-10">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label7" runat="server" Text="Transacciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div id="divScrollTransacciones" onscroll="saveScrollPosTransacciones();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdTransacciones" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                        Width="100%" AutoGenerateColumns="False" OnSelectedIndexChanged="grdTransacciones_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                                        <Columns>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Codigo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoTranGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_transaccion")%> '></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="D/C">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDCGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "deb_cre")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                        </Columns>
                                        <SelectedRowStyle BackColor="Yellow" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="col-10">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label8" runat="server" Text="Concepto" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div id="divScrollConcepto" onscroll="saveScrollPosConcepto();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdConcepto" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" OnSelectedIndexChanged="grdConcepto_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Codigo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodConTranGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_concepto")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDesConTranGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Abreviado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAbreviadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "abreviado")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Afecta Caja">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAfecCajaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "afecta_caja")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Contabiliza">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblContaConTranGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "contabiliza")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Visualiza">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblConTraVisuaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "visualiza")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo Tran.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoTranGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_TRANSACCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ID Tran." Visible="False">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIDTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID_TRANSA")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                        </Columns>
                                        <SelectedRowStyle BackColor="Yellow" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div style="display: none">
                            <asp:Label ID="lblCodProducto" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblCodTran" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblConcepTransa" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblAccionTransa" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                        </div>

                    </asp:Panel>
                </div>
                <div class="col-6 caja">
                    <asp:Panel ID="pnlProcesosContables" runat="server">
                        <asp:TabContainer ID="TabContainer1" runat="server" Height="440px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                            <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="CUENTAS CONTABLES">
                                <ContentTemplate>
                                    <div class="col-10">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-3">
                                                <asp:Label ID="Label29" runat="server" Text="T.DOC"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtTipoDoc" runat="server" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="ddlTipoDocument" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoDocument_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label31" runat="server" Text="Estado"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlEstado" runat="server" CssClass="col-9" AutoPostBack="True">
                                                    <asp:ListItem>Seleccionar</asp:ListItem>
                                                    <asp:ListItem Value="M">Mayorizado</asp:ListItem>
                                                    <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-3">
                                                <asp:Label ID="Label9" runat="server" Text="Concepto"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtConcepto" runat="server" Height="40px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-2">
                                                <div class="col-10 caja">
                                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                                </div>
                                                <div class="col-10 caja">
                                                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                                                </div>
                                                <div style="display: none">
                                                    <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta" Style="display: none;" OnClick="cmdCargarCuenta_Click" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label10" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div style="width: 3%">
                                                <asp:Label ID="Label43" runat="server" Text="R"></asp:Label>
                                                <br />
                                                <asp:CheckBox ID="chkR" runat="server" />
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label39" runat="server" Text="Tipo Cuenta"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodTipCuenta" runat="server" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="ddlTipoCuenta" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoCuenta_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label40" runat="server" Text="Cuenta"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodCuenta" runat="server" CssClass="col-7" AutoPostBack="True" OnTextChanged="txtCodCuenta_TextChanged"></asp:TextBox>
                                                <asp:Button ID="btnCargaCuentas" runat="server" CssClass="botonesAbrePopUp" OnClick="btnCargaCuentas_Click" Text="..." />

                                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                                    BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                                    OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                                    OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado"
                                                    TargetControlID="btnCargaCuentas">
                                                </asp:ModalPopupExtender>
                                                <input id="Hidden1" type="hidden" />
                                                <asp:Label ID="lblMenCuenta" runat="server"></asp:Label>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="lblNomCuenta" runat="server"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:Label ID="Label41" runat="server" Text="Concepto"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtConceptoDet" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                            <div class="col-1">
                                                <asp:Label ID="Label2" runat="server" Text="D/C"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlDCDetalle" runat="server" AutoPostBack="True" CssClass="col-9">
                                                    <asp:ListItem>D</asp:ListItem>
                                                    <asp:ListItem>C</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label3" runat="server" Text="C"></asp:Label>
                                                <br />
                                                <asp:CheckBox ID="chkC" runat="server" />
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label4" runat="server" Text="DG"></asp:Label>
                                                <br />
                                                <asp:CheckBox ID="chkDG" runat="server" />
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label5" runat="server" Text="DI"></asp:Label>
                                                <br />
                                                <asp:CheckBox ID="chkDI" runat="server" />
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label42" runat="server" Text="Cod Campo"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodCampo" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="ddlCodCampo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCodCampo_SelectedIndexChanged" CssClass="col-7">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnAgregarDet" runat="server" OnClick="btnAgregarDet_Click" Text="Agregar" CssClass="col-10" />
                                                <asp:Label ID="lblNewMod" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblNumGrid" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Panel ID="Panel17" runat="server" ScrollBars="Vertical" Height="150px">
                                                <asp:GridView ID="grdDetalleConta" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                                    AutoGenerateColumns="False" OnRowCommand="grdDetalleConta_RowCommand" EmptyDataText="No hay Datos...">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="R">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblReingresoRGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_REINGRESO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="TC">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodTipCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIP_CUE_CODIGO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="T. C. Descripción">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTipCuentaDesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIP_CUE_DESCRIPCION")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>


                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Cuenta">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodCueContGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_CODIGO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Cuenta Descripción">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNomCuetaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_DESCRIPCION")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Concepto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_CONCEPTO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="D/C">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDevCredGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_CRE_DEB")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="C">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCompromisoCGRS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_COMPROMISO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="DG">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDevenGACGRS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_DEVEN_GA")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="DI">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDevenINGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_DEVEN_IN")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Campo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodCampoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_CAMPO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">

                                                            <ItemStyle ForeColor="Red" />
                                                        </asp:ButtonField>

                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>
                            <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="PROCESOS CONTABLES">
                                <ContentTemplate>
                                    <div class="col-10">
                                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label11" runat="server" Text="Procesos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label36" runat="server" Text="Des. Proc. Conta:"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodDescProcConta" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                                                <asp:DropDownList ID="ddlDescProcContable" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlDescProcContable_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label37" runat="server" Text="Tipo "></asp:Label>
                                                <br />

                                                <asp:DropDownList ID="ddlTipoProConta" runat="server" AutoPostBack="True" CssClass="col-9">
                                                    <asp:ListItem Value="1">Oficina Elabora</asp:ListItem>
                                                    <asp:ListItem Value="2">Pertenece Socio</asp:ListItem>
                                                    <asp:ListItem Value="3">Administracion</asp:ListItem>
                                                    <asp:ListItem Value="4">Tesoreria</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label38" runat="server" Text="Forzar "></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlForzar" runat="server" AutoPostBack="True" CssClass="col-9">
                                                    <asp:ListItem Value="S">SI</asp:ListItem>
                                                    <asp:ListItem Value="N">NO</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnGuardarProConta" runat="server" Text="Guardar" OnClick="btnGuardarProConta_Click" CssClass="col-10" />
                                            </div>

                                            <div class="col-2 caja">
                                                <asp:Button ID="btnEliminarProConta" runat="server" Text="Eliminar" OnClick="btnEliminarProConta_Click" CssClass="col-10" />
                                            </div>
                                            <div style="display: none">
                                                <asp:Label ID="lblCodProConta" runat="server" Visible="False"></asp:Label>
                                                <asp:Label ID="lblAccionConta" runat="server" Visible="False"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Panel ID="Panel19" runat="server" Width="100%" Height="110px" ScrollBars="Vertical">
                                                <asp:GridView ID="grdProcesosContables" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" OnRowCommand="grdProcesosContables_RowCommand" EmptyDataText="No hay Datos...">
                                                    <Columns>
                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Codigo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PROC_CONTABLE")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Desc. Proc. Contable">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDesProcContableGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_PROC_CONTABLE")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Tipo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTipoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                                            </ItemTemplate>

                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Forzar Cont.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblForzarGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FORZAR_CONTABILIZACION")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px; border-bottom: 1px solid #c2c2c2">
                                            <asp:Label ID="Label12" runat="server" Text="Contabilización" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        </div>
                                        <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label33" runat="server" Text="T. DOC."></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodTipDocConta" runat="server" CssClass="col-2"></asp:TextBox>
                                                <asp:TextBox ID="txtTipDesConConta" runat="server" CssClass="col-7"></asp:TextBox>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label34" runat="server" Text="Periodo"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtPeriodoConta" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label35" runat="server" Text="Estado"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtEstadoConta" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Panel ID="Panel18" runat="server" Width="100%" Height="150px" ScrollBars="Vertical">
                                                <asp:GridView ID="grdContabilizaProConta" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False" EmptyDataText="No hay Datos...">
                                                    <Columns>

                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="T.C.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodTipCueGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIP_CUE_CODIGO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="T.C. Des.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNomTipCuetaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIP_CUE_DESCRIPCION")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>


                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Cuenta">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_CODIGO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Cuenta Des.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNomCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_DESCRIPCION")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="D/C">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDCContaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_CRE_DEB")%> '></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>
                        </asp:TabContainer>
                    </asp:Panel>
                </div>
            </div>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>

            <div id="pnlListado" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="listadoPlanCuentas.aspx?tipoCuenta=<%= txtCodTipCuenta.Text %>&codigomoneda=<%= ddlMoneda.SelectedValue %>&textoretorno=Hidden1"
                    style="height: 500px; width: 900px;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
