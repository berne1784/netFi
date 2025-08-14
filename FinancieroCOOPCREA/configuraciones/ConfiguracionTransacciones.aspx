<%@ Page Language="C#" Title="Configuración de Transacciones" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ConfiguracionTransacciones.aspx.cs" Inherits="Configuracion_ConfiguracionTransacciones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }


        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function CheckOtherIsCheckedByGVID(spanChk) {

            var IsChecked = spanChk.checked;
            if (IsChecked) {
                spanChk.parentElement.parentElement.style.backgroundColor = 'yellow'; //#228b22
                spanChk.parentElement.parentElement.style.color = 'white';
            }
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=grdTipoInteres.ClientID%>");
            var items = Parent.getElementsByTagName('input');
            for (i = 0; i < items.length; i++) {
                if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                    if (items[i].checked) {
                        items[i].checked = false;
                        items[i].parentElement.parentElement.style.backgroundColor = 'white'

                        items[i].parentElement.parentElement.style.color = 'black';
                    }
                }
            }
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
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosProductos();
            setScrollPosProductosDatos();
            setScrollPosTransacciones();
            setScrollPosCaptaciones();
            setScrollPosCopiarDatos();
            setScrollPosTransaccionesTransa();
            setScrollPosConceptoTransa();
            setScrollPosConcepTransa();
            setScrollPosConfInt();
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

        /******************************************/
        function saveScrollPosProductosDatos() {
            try {
                document.getElementById("<%=scrollPosProductosDatos.ClientID%>").value = document.getElementById("divScrollProductosDatos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosProductosDatos() {
            try {
                document.getElementById("divScrollProductosDatos").scrollTop = document.getElementById("<%=scrollPosProductosDatos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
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

        /******************************************/
        function saveScrollPosCaptaciones() {
            try {
                document.getElementById("<%=scrollPosCaptaciones.ClientID%>").value = document.getElementById("divScrollCaptaciones").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCaptaciones() {
            try {
                document.getElementById("divScrollCaptaciones").scrollTop = document.getElementById("<%=scrollPosCaptaciones.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
        function saveScrollPosCopiarDatos() {
            try {
                document.getElementById("<%=scrollPosCopiarDatos.ClientID%>").value = document.getElementById("divScrollCopiarDatos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCopiarDatos() {
            try {
                document.getElementById("divScrollCopiarDatos").scrollTop = document.getElementById("<%=scrollPosCopiarDatos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
        function saveScrollPosTransaccionesTransa() {
            try {
                document.getElementById("<%=scrollPosTransaccionesTransa.ClientID%>").value = document.getElementById("divScrollTransaccionesTransa").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosTransaccionesTransa() {
            try {
                document.getElementById("divScrollTransaccionesTransa").scrollTop = document.getElementById("<%=scrollPosTransaccionesTransa.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
        function saveScrollPosConceptoTransa() {
            try {
                document.getElementById("<%=scrollPosConceptoTransa.ClientID%>").value = document.getElementById("divScrollConceptoTransa").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosConceptoTransa() {
            try {
                document.getElementById("divScrollConceptoTransa").scrollTop = document.getElementById("<%=scrollPosConceptoTransa.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
        function saveScrollPosConcepTransa() {
            try {
                document.getElementById("<%=scrollPosConcepTransa.ClientID%>").value = document.getElementById("divScrollConcepTransa").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosConcepTransa() {
            try {
                document.getElementById("divScrollConcepTransa").scrollTop = document.getElementById("<%=scrollPosConcepTransa.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
        function saveScrollPosConfInt() {
            try {
                document.getElementById("<%=scrollPosConfInt.ClientID%>").value = document.getElementById("divScrollConfInt").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosConfInt() {
            try {
                document.getElementById("divScrollConfInt").scrollTop = document.getElementById("<%=scrollPosConfInt.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

    </script>
    <input type="hidden" id="scrollPosProductos" name="scrollPosProductos" value="0" runat="server" />
    <input type="hidden" id="scrollPosProductosDatos" name="scrollPosProductosDatos" value="0" runat="server" />
    <input type="hidden" id="scrollPosTransacciones" name="scrollPosTransacciones" value="0" runat="server" />
    <input type="hidden" id="scrollPosCaptaciones" name="scrollPosCaptaciones" value="0" runat="server" />
    <input type="hidden" id="scrollPosCopiarDatos" name="scrollPosCopiarDatos" value="0" runat="server" />
    <input type="hidden" id="scrollPosTransaccionesTransa" name="scrollPosTransaccionesTransa" value="0" runat="server" />
    <input type="hidden" id="scrollPosConceptoTransa" name="scrollPosConceptoTransa" value="0" runat="server" />
    <input type="hidden" id="scrollPosConcepTransa" name="scrollPosConcepTransa" value="0" runat="server" />
    <input type="hidden" id="scrollPosConfInt" name="scrollPosConfInt" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox3" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox4" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox5" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="CONFIGURACIÓN DE TRANSACCIONES"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap" style="display: none">
                <div class="col-1">
                    <asp:Label ID="Label28" runat="server" Text="Moneda : "></asp:Label>
                </div>
                <div class="col-2">
                    <asp:DropDownList ID="ddlMoneda" runat="server" CssClass="col-10" AutoPostBack="True" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
            </div>

            <div class="col-10 flex flex-wrap">
                <asp:TabContainer ID="TabContainer4" runat="server" ActiveTabIndex="1" Height="600px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                    <asp:TabPanel ID="TabPanel11" runat="server" HeaderText="PRODUCTOS">
                        <ContentTemplate>
                            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="1" Height="380px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="TabPanel1">
                                    <HeaderTemplate>LISTADO DE PRODUCTOS</HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                            <ContentTemplate>
                                                <div id="divScrollProductos" onscroll="saveScrollPosProductos();" class="tablaFija" style="height: 360px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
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
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </ContentTemplate>
                                </asp:TabPanel>

                                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="TabPanel2">
                                    <HeaderTemplate>MANTENIMIENTO DE PRODUCTOS</HeaderTemplate>
                                    <ContentTemplate>
                                        <div class="col-10 flex flex-just-center">
                                            <div class="col-5 caja">
                                                <div class="col-10 flex flex-wrap flex-align-content-center">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label2" runat="server" Text="Codigo : "></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCodigo" runat="server" CssClass="col-2"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="txtCodigo_FilteredTextBoxExtender" FilterType="Numbers"
                                                            runat="server" TargetControlID="txtCodigo" Enabled="True">
                                                        </asp:FilteredTextBoxExtender>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label3" runat="server" Text="Descripción : "></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label29" runat="server" Text="Estado: "></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:DropDownList ID="ddlEstadoProductos" CssClass="col-2" runat="server" AutoPostBack="True">
                                                            <asp:ListItem Value="A">Activo</asp:ListItem>
                                                            <asp:ListItem Value="I">Inactivo</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                                    <div class="col-2 caja">
                                                        <asp:Button ID="btnNuevo" runat="server" Text="NUEVO" OnClick="btnNuevo_Click" CssClass="col-10" />
                                                    </div>
                                                    <div class="col-2 caja">
                                                        <asp:Button ID="btnGrabar" runat="server" Text="GRABAR" OnClick="btnGrabar_Click" CssClass="col-10" />
                                                    </div>
                                                    <div class="col-2 caja">
                                                        <asp:Button ID="btnEliminarProductos" runat="server" CssClass="col-10" Text="ELIMINAR" Enabled="False" OnClick="btnEliminarProductos_Click" />
                                                    </div>
                                                    <div style="display: none">
                                                        <asp:Label ID="lblAccionProducto" runat="server" Visible="False"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:TabPanel>

                                <asp:TabPanel ID="TabPanel6" runat="server" HeaderText="TabPanel2">
                                    <HeaderTemplate>LISTADO DE PRODUCTOS</HeaderTemplate>
                                    <ContentTemplate>
                                        <div class="col-10">
                                            <div id="divScrollProductosDatos" onscroll="saveScrollPosProductosDatos();" class="tablaFija" style="height: 360px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                <asp:GridView ID="grdDatos" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                                    AutoGenerateColumns="False" OnSelectedIndexChanged="grdDatos_SelectedIndexChanged" Width="100%" EmptyDataText="No hay datos...">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Codigo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigoProdGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Descripción">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblProdDescripGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Asignado">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblProdAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ASIGNADO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Asignado">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblProdAsig1GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ASIGNADO1")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Est.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblEstadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>

                                                        <asp:CommandField ShowSelectButton="True" />

                                                    </Columns>
                                                    <SelectedRowStyle BackColor="Yellow" />
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:TabPanel>
                            </asp:TabContainer>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="TabPanel12" runat="server" HeaderText="TRANSACCIONES Y CAPTACIONES">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap">
                                <div class="col-5 caja">
                                    <div class="col-10">
                                        <div id="divScrollTransacciones" onscroll="saveScrollPosTransacciones();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                            <asp:GridView ID="grdTransacciones" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                                AutoGenerateColumns="False" OnSelectedIndexChanged="grdTransacciones_SelectedIndexChanged" EmptyDataText="No Hay datos...">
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
                                        <asp:TabContainer ID="TabContainer3" runat="server" ActiveTabIndex="0" Height="347px"
                                            Width="100%" CssClass="tabs flex flex-wrap col-10">
                                            <asp:TabPanel ID="TabPanel7" runat="server" HeaderText="TabPanel1">
                                                <HeaderTemplate>MANTENIMIENTO TRANSACCIÓN</HeaderTemplate>
                                                <ContentTemplate>
                                                    <div class="col-10">
                                                        <div class="col-10 flex flex-wrap flex-align-content-center">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label4" runat="server" Text="Código: "></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtCodigoTran" runat="server" CssClass="col-2"></asp:TextBox>
                                                                <asp:FilteredTextBoxExtender ID="txtCodigoTran_FilteredTextBoxExtender1" FilterType="Numbers"
                                                                    runat="server" TargetControlID="txtCodigoTran" Enabled="True">
                                                                </asp:FilteredTextBoxExtender>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label5" runat="server" Text="Descripción:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtDescripcionTran" runat="server" CssClass="col-9"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label6" runat="server" Text="Abreviado:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtAbreviado" CssClass="col-2" runat="server"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label7" runat="server" Text="Afecta Caja:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:DropDownList ID="ddlAfectaCaja" runat="server" CssClass="col-2" AutoPostBack="True"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label8" runat="server" Text="Contabiliza:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:DropDownList ID="ddlContabiliza" CssClass="col-2" runat="server" AutoPostBack="True"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label9" runat="server" Text="Visualiza:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:DropDownList ID="ddlVisualiza" CssClass="col-2" runat="server" AutoPostBack="True"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label10" runat="server" Text="ID. Transacción:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:DropDownList ID="ddlIdTransa" CssClass="col-4" runat="server" AutoPostBack="True"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label30" runat="server" Text="Valor Transacción:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtValTransaccion" CssClass="col-2 txt-align-right" runat="server">0</asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                                            <div class="col-2 caja">
                                                                <asp:Button ID="btnNuevaTran" runat="server" Text="NUEVO" OnClick="btnNuevaTran_Click" CssClass="col-10" />
                                                            </div>
                                                            <div class="col-2 caja">
                                                                <asp:Button ID="btnGuardarTran" runat="server" Text="GRABAR" OnClick="btnGuardarTran_Click" CssClass="col-10" />
                                                            </div>
                                                            <div class="col-2 caja">
                                                                <asp:Button ID="btnEliManTran" runat="server" Text="ELIMINAR" CssClass="col-10" OnClick="btnEliManTran_Click" Enabled="False" />
                                                            </div>
                                                        </div>
                                                        <div style="display: none">
                                                            <asp:Label ID="lblCodConcepto" runat="server" Visible="False"></asp:Label>
                                                            <asp:Label ID="lblAccionTransa" runat="server" Visible="False"></asp:Label>
                                                        </div>
                                                    </div>
                                                </ContentTemplate>
                                            </asp:TabPanel>

                                            <asp:TabPanel ID="TabPanel9" runat="server" HeaderText="TabPanel1">
                                                <HeaderTemplate>COPIAR DATOS</HeaderTemplate>
                                                <ContentTemplate>
                                                    <div class="col-10">
                                                        <div>
                                                            <div id="divScrollCopiarDatos" onscroll="saveScrollPosCopiarDatos();" class="tablaFija" style="height: 100px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                                <asp:GridView ID="grdProductoTransa" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                                                    AutoGenerateColumns="False" Width="100%" OnSelectedIndexChanged="grdProductoTransa_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Codigo">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblCodGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Producto">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblProdGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "producto")%> '></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                                                    </Columns>
                                                                    <SelectedRowStyle BackColor="Yellow" />
                                                                </asp:GridView>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="col-10" style="margin-top: 5px">
                                                        <div id="divScrollTransaccionesTransa" onscroll="saveScrollPosTransaccionesTransa();" class="tablaFija" style="height: 100px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                            <asp:GridView ID="grdTransaccionesTransa" runat="server" CssClass="table" AutoGenerateColumns="False" Width="100%"
                                                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnSelectedIndexChanged="grdTransaccionesTransa_SelectedIndexChanged" EmptyDataText="No Hay Datos...">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Codigo">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCodTranGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_transaccion")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Descripción">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblDesTranGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="D/C">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblDCTranGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "deb_cre")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                                                </Columns>
                                                                <SelectedRowStyle BackColor="Yellow" />
                                                            </asp:GridView>
                                                        </div>
                                                    </div>

                                                    <div class="col-10" style="margin-top: 5px">
                                                        <div id="divScrollConceptoTransa" onscroll="saveScrollPosConceptoTransa();" class="tablaFija" style="height: 100px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                            <asp:GridView ID="grdConceptoTransa" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False" EmptyDataText="No hay Datos...">
                                                                <Columns>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Codigo">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCodConcepGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_concepto")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Descripción">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblDesConcepGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Abreviado">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblAbreConcepGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "abreviado")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Afecta Caja">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblAfecCajaConcepGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "afecta_caja")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Contabiliza">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblContaConcepGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "contabiliza")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Visualiza">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblVisuaConcepGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "visualiza")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Tipo Tran.">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblTipTranConcepGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_TRANSACCION")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="ID. Tran.">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblIDTranConcepGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID_TRANSA")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                                        <div class="col-2 caja">
                                                            <asp:Button ID="btnCopiar" runat="server" Text="COPIAR" OnClick="btnCopiar_Click" CssClass="col-10" />
                                                        </div>
                                                    </div>

                                                    <div style="display: none">
                                                        <asp:Label ID="lblCodProTransa" runat="server" Visible="False"></asp:Label>
                                                        <asp:Label ID="lblCodTransaccionTransa" runat="server" Visible="False"></asp:Label>
                                                    </div>
                                                </ContentTemplate>
                                            </asp:TabPanel>


                                            <asp:TabPanel ID="TabPanel8" runat="server" HeaderText="TabPanel1">
                                                <HeaderTemplate>MANTENIMIENTO CAPITALIZACIÓN</HeaderTemplate>
                                                <ContentTemplate>
                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label11" runat="server" Text="Codigo:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtCodigoManCapita" CssClass="col-2" runat="server" ReadOnly="True"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label12" runat="server" Text="Tipo:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:DropDownList ID="ddlTipoManCapita" CssClass="col-2" runat="server" AutoPostBack="True"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label13" runat="server" Text="Valor:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtValorManCapita" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="txtValorManCapita_FilteredTextBoxExtender1" FilterType="Numbers"
                                                                runat="server" TargetControlID="txtValorManCapita" Enabled="True">
                                                            </asp:FilteredTextBoxExtender>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label14" runat="server" Text="Periodicidad:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:DropDownList ID="ddlPeriManCapita" CssClass="col-2" runat="server" AutoPostBack="True"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                        <div class="col-2">
                                                            <asp:Label ID="Label15" runat="server" Text="Forma Proceso:"></asp:Label>
                                                        </div>
                                                        <div class="col-8">
                                                            <asp:TextBox ID="txtFormaProcesoManCapita" runat="server" CssClass="col-9"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                                        <div class="col-2 caja">
                                                            <asp:Button ID="btnNuevoManCapita" runat="server" OnClick="btnNuevoManCapita_Click" Text="NUEVO" CssClass="col-10" />
                                                        </div>
                                                        <div class="col-2 caja">
                                                            <asp:Button ID="btnGuardarManCapita" runat="server" OnClick="btnGuardarManCapita_Click" Text="GRABAR" CssClass="col-10" />
                                                        </div>
                                                        <div class="col-2 caja">
                                                            <asp:Button ID="btnEliManCapita" runat="server" CssClass="col-10" Text="ELIMINAR" OnClick="btnEliManCapita_Click" Enabled="False" />
                                                        </div>
                                                    </div>

                                                    <div style="display: none">
                                                        <asp:Label ID="lblCodManCapita" runat="server" Visible="False"></asp:Label>
                                                        <asp:Label ID="lblAccionCapitalizacion" runat="server" Visible="False"></asp:Label>
                                                    </div>
                                                </ContentTemplate>
                                            </asp:TabPanel>

                                            <asp:TabPanel ID="TabPanel10" runat="server" HeaderText="TabPanel1">
                                                <HeaderTemplate>MANTENIMIENTO INTERES</HeaderTemplate>
                                                <ContentTemplate>
                                                    <asp:Panel ID="Panel15" runat="server">
                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label27" runat="server" Text="Cod. Ran.:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtManIntCodRango" CssClass="col-2 txt-align-right" runat="server" ReadOnly="True"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label16" runat="server" Text="Ran. Inicial:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtManIntRanIni" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label17" runat="server" Text="Ran. Final:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtManIntRanFin" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label18" runat="server" Text="Tipo:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtManIntTipo" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label19" runat="server" Text="Periodicidad:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:DropDownList ID="ddlManIntPeriodicidad" CssClass="col-2" runat="server" AutoPostBack="True"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label20" runat="server" Text="Fecha Vig. Inicial:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtManIntFecVigIni" runat="server" CssClass="col-2"></asp:TextBox>

                                                                <asp:MaskedEditExtender ID="txtManIntFecVigIni_MaskedEditExtender"
                                                                    Mask="99/99/9999"
                                                                    MaskType="Date"
                                                                    runat="server" TargetControlID="txtManIntFecVigIni" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True">
                                                                </asp:MaskedEditExtender>

                                                                <asp:CalendarExtender ID="txtManIntFecVigIni_CalendarExtender"
                                                                    runat="server"
                                                                    Enabled="True"
                                                                    Format="dd/MM/yyyy"
                                                                    PopupButtonID="Image1"
                                                                    TargetControlID="txtManIntFecVigIni">
                                                                </asp:CalendarExtender>

                                                                <asp:Image ID="Image1" runat="server"
                                                                    ImageUrl="~/Images/Calendar_scheduleHS.png" Style="width: 16px" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label21" runat="server" Text="Fecha Vig. Final:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtManIntFecVigFin" runat="server" CssClass="col-2"></asp:TextBox>

                                                                <asp:MaskedEditExtender ID="txtManIntFecVigFin_MaskedEditExtender"
                                                                    Mask="99/99/9999"
                                                                    MaskType="Date"
                                                                    runat="server" TargetControlID="txtManIntFecVigFin" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True">
                                                                </asp:MaskedEditExtender>

                                                                <asp:CalendarExtender ID="txtManIntFecVigFin_CalendarExtender"
                                                                    runat="server"
                                                                    Enabled="True"
                                                                    Format="dd/MM/yyyy"
                                                                    PopupButtonID="Image3"
                                                                    TargetControlID="txtManIntFecVigFin">
                                                                </asp:CalendarExtender>

                                                                <asp:Image ID="Image3" runat="server"
                                                                    ImageUrl="~/Images/Calendar_scheduleHS.png" Style="width: 16px" />
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label22" runat="server" Text="Base Cal. 1:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtManIntBasCal1" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                                <asp:FilteredTextBoxExtender ID="txtManIntBasCal1_FilteredTextBoxExtender1" FilterType="Numbers"
                                                                    runat="server" TargetControlID="txtManIntBasCal1" Enabled="True">
                                                                </asp:FilteredTextBoxExtender>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label23" runat="server" Text="Base Cal. 2:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtManIntBasCal2" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                                <asp:FilteredTextBoxExtender ID="txtManIntBasCal2_FilteredTextBoxExtender1" FilterType="Numbers"
                                                                    runat="server" TargetControlID="txtManIntBasCal2" Enabled="True">
                                                                </asp:FilteredTextBoxExtender>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label24" runat="server" Text="Tasa :"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtManIntTasa" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label25" runat="server" Text="Ran. Ini. Tiem.:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtManIntRanIniTiem" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                                <asp:FilteredTextBoxExtender ID="txtManIntRanIniTiem_FilteredTextBoxExtender1" FilterType="Numbers"
                                                                    runat="server" TargetControlID="txtManIntRanIniTiem" Enabled="True">
                                                                </asp:FilteredTextBoxExtender>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label26" runat="server" Text="Ran. Final Tiem.:"></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtManIntRanFinTiem" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                                                <asp:FilteredTextBoxExtender ID="txtManIntRanFinTiem_FilteredTextBoxExtender1" FilterType="Numbers"
                                                                    runat="server" TargetControlID="txtManIntRanFinTiem" Enabled="True">
                                                                </asp:FilteredTextBoxExtender>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px"> 
                                                             <div class="col-2">
                                                                <asp:Label ID="lblCanal" runat="server" Text="Canal: "></asp:Label>
                                                            </div> 
                                                             <div class="col-8">
                                                                <asp:DropDownList ID="drCanal" runat="server" CssClass="col-2"> 
                                                                    <asp:ListItem Selected="True" Value="T">Tradicional</asp:ListItem>
                                                                    <asp:ListItem Value="E">Electrónica</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                            <div class="col-2 caja">
                                                                <asp:Button ID="btnNuevoManInteres" runat="server" Text="NUEVO" CssClass="col-10" OnClick="btnNuevoManInteres_Click" />
                                                            </div>
                                                            <div class="col-2 caja">
                                                                <asp:Button ID="btnGuardarManInteres" runat="server" Text="GRABAR" CssClass="col-10" OnClick="btnGuardarManInteres_Click" />
                                                            </div>
                                                            <div class="col-2 caja">
                                                                <asp:Button ID="btnEliManTasaInte" runat="server" Text="ELIMINAR" CssClass="col-10" OnClick="btnEliManTasaInte_Click" Enabled="False" />
                                                            </div>
                                                        </div>


                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:TabPanel>
                                        </asp:TabContainer>
                                    </div>
                                </div>
                                <div class="col-5 caja">
                                    <div class="col-10">
                                        <div id="divScrollCaptaciones" onscroll="saveScrollPosCaptaciones();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                            <asp:GridView ID="grdCaptaciones" runat="server" AutoGenerateColumns="False" CssClass="table"
                                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                                OnSelectedIndexChanged="grdCaptaciones_SelectedIndexChanged" Width="100%" EmptyDataText="No hay Datos...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Codigo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodCapVisGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_capta_vista")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripción">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDesCapGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                                </Columns>
                                                <SelectedRowStyle BackColor="Yellow" />
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="col-10">
                                        <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="0" Height="347px"
                                            Width="100%" AutoPostBack="True" CssClass="MyTabStyle">
                                            <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="TabPanel1">
                                                <HeaderTemplate>CONCEPTO TRANSACCIÓN</HeaderTemplate>
                                                <ContentTemplate>
                                                    <asp:Panel ID="pnlConcepto" runat="server">
                                                        <div id="divScrollConcepTransa" runat-="server" onscroll="saveScrollPosConcepTransa();" class="tablaFija" style="height: 169px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                            <asp:GridView ID="grdConcepto" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                                                Width="100%" AutoGenerateColumns="False" OnSelectedIndexChanged="grdConcepto_SelectedIndexChanged">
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
                                                                    <asp:CommandField ShowSelectButton="True" />
                                                                </Columns>
                                                                <SelectedRowStyle BackColor="Yellow" />
                                                            </asp:GridView>
                                                        </div>
                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:TabPanel>

                                            <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="TabPanel1">
                                                <HeaderTemplate>TIPO INTERES</HeaderTemplate>
                                                <ContentTemplate>
                                                    <div class="col-10">
                                                        <asp:GridView ID="grdTipoInteres" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                                            Width="100%" AutoGenerateColumns="False" OnSelectedIndexChanged="grdTipoInteres_SelectedIndexChanged" EmptyDataText="No hay Datos">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Codigo" Visible="True">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCodTipInteGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_tip_int_capta_vista")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Descripción">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDesTipIntGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Selección">
                                                                    <ItemTemplate>
                                                                        <asp:RadioButton ID="rbSelecciona" runat="server" AutoPostBack="true" Checked='<%# DataBinder.Eval(Container.DataItem, "seleccion").Equals("S") ? true : false %> ' OnCheckedChanged="rbSelecciona_CheckedChanged"
                                                                            onclick="javascript:CheckOtherIsCheckedByGVID(this);" />
                                                                    </ItemTemplate>
                                                                    <ItemStyle Width="20px" />
                                                                </asp:TemplateField>
                                                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                                            </Columns>
                                                            <SelectedRowStyle BackColor="Yellow" />
                                                        </asp:GridView>
                                                    </div>

                                                    <div class="col-10" style="margin-top:5px">
                                                        <div id="divScrollConfInt" runat-="server" onscroll="saveScrollPosConfInt();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                            <asp:GridView ID="grdConfInt" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%" 
                                                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnSelectedIndexChanged="grdConfInt_SelectedIndexChanged" 
                                                                EmptyDataText="No hay Datos...">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Ran. Inicial">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblRanInicialGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "rango_inicial")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Ran. Final">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblRanFinalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "rango_final")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Tipo">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblTipoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "tipo")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Periodicidad">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblPerioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "periodicidad")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Fecha Vig. Ini.">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblFecVigIniGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "fecha_vigencia_inicial")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Fecha Vig. Final">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblFecVigFinGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "fecha_vigencia_final")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Base Cal. 1">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblBaseCal1GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "base_calculo1")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Base Cal. 2">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblBaseCal2GRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "base_calculo2")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Tasa">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblTasaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "tasa")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Ran. Ini. Tiem.">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblRanIniTiemGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "rango_inicial_tiempo")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Ran. Final Tiem.">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblRanFinTiemGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "rango_final_tiempo")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Cod. Ran.">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCodRanGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_rango")%> '></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                                                                </Columns>
                                                                <SelectedRowStyle BackColor="Yellow" />
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                </ContentTemplate>
                                            </asp:TabPanel>

                                            <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="TabPanel1">
                                                <HeaderTemplate>CONF. CAPITALIZACIÓN</HeaderTemplate>
                                                <ContentTemplate>

                                                    <asp:Panel ID="Panel6" runat="server">
                                                        <asp:GridView ID="grdSeleCapta" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" 
                                                            AutoGenerateColumns="False" OnSelectedIndexChanged="grdSeleCapta_SelectedIndexChanged">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Tipo Poroceso">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTipProGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "tipo_proceso")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Valor">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblValorGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "valor")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Periodicidad">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPerioCapiGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "periodicidad")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Forma Proceso">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblForProCapiGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "forma_proceso")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Codigo">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCodCapiGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_para_capitaliza")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:CommandField ShowSelectButton="True" />
                                                            </Columns>
                                                            <SelectedRowStyle BackColor="Yellow" />
                                                        </asp:GridView>
                                                    </asp:Panel>

                                                </ContentTemplate>
                                            </asp:TabPanel>
                                        </asp:TabContainer>
                                    </div>
                                </div>
                            </div>
                            <div style="display: none">
                                <asp:Label ID="lblCodProducto" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblCodCapta" runat="server" Visible="False"></asp:Label>

                                <asp:Label ID="lblCodTran" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblCodTipInt" runat="server" Visible="False"></asp:Label>

                                <asp:Label ID="lblCHK" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblAccionTI" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblAccionCopiar" runat="server" Visible="False"></asp:Label>

                                <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>

                                <asp:Label ID="lblCodProMan" runat="server" Visible="False"></asp:Label>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                </asp:TabContainer>
            </div>

            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar"
                PopupControlID="pnlCargaBusqueda" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container">
                    <div class="modal-header" id="Div3" style="text-align: center; width: 320px">
                        <div class="TitlebarLeft" style="text-align: center">
                            <h2>Ingrese la Clave</h2>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center">
                            <asp:Label ID="lblMensajeError" runat="server"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5">
                                <asp:TextBox ID="txtClaveElimina" runat="server" TextMode="Password" CssClass="col-10"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3 caja">
                                <asp:Button ID="btnEliminarClaProductos" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminarClaProductos_Click" />
                            </div>

                            <div class="col-3 caja">
                                <asp:Button ID="btnSalirIngreClave" runat="server" Text="Salir" CssClass="col-10" OnClick="btnSalirIngreClave_Click" />
                                <input id="btnOkpnlBuscar" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
