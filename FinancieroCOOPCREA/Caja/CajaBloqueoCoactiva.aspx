<%@ Page Language="C#" Title="Bloqueo de Coactivas" EnableEventValidation="false" AutoEventWireup="true" CodeFile="CajaBloqueoCoactiva.aspx.cs" Inherits="Caja_CajaBloqueoCoactiva" MasterPageFile="~/principal.master" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%--<script src="../js/jquery.min.js"></script>--%>
    <script languaje="javascript" type="text/javascript">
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
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDatos();
        }

        function saveScrollPosDatos() {
            try {
                document.getElementById("<%=scrollPosDatos.ClientID%>").value = document.getElementById("divScrollDatos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDatos() {
            try {
                document.getElementById("divScrollDatos").scrollTop = document.getElementById("<%=scrollPosDatos.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosDatos" name="scrollPosDatos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 caja flex flex-just-center">
                <asp:Label ID="Label5" runat="server" Text="BLOQUEO POR COACTIVAS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">


                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2c2; margin-top: 10px">
                        <asp:Label ID="Label10" runat="server" Text="Carga 1" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja" style="display: none">
                            <asp:Button ID="btnFormato" Text="Descargar Form. C1" CssClass="col-10" runat="server" OnClick="btnFormato_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnNuevo" Text="Nuevo" CssClass="col-10" runat="server" OnClick="btnNuevo_Click" />
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-7">
                            <asp:FileUpload ID="fullArchivo" CssClass="col-10" runat="server" BackColor="#FFFF66" />
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">

                        <div class="col-3 caja">
                            <asp:Button ID="btnImportarC1" Text="Importar C.1" CssClass="col-10" runat="server" OnClick="btnImportarC1_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnExportar" Text="Exportar C.1" CssClass="col-10" runat="server" OnClick="btnExportar_Click" />
                        </div>

                    </div>
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2c2; margin-top: 10px">
                        <asp:Label ID="Label11" runat="server" Text="Carga 2" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-7">
                            <asp:FileUpload ID="fullArchivo2" CssClass="col-10" runat="server" BackColor="#FFFF66" />
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnImportarC2" Text="Importar C.2" CssClass="col-10" runat="server" OnClick="btnImportarC2_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnProcesar" Text="Procesar Coactiva" CssClass="col-10" runat="server" OnClick="btnProcesar_Click" />
                        </div>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2c2; margin-top: 10px">
                        <asp:Label ID="Label1" runat="server" Text="Busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>


                    <div class="col-10" style="margin-top: 5px">

                        <asp:Panel ID="PanelSecuencia" runat="server" Height="150px" Width="100%">
                            <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:Label ID="Label4" runat="server" Text="Secuencia Nro. :" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-7">
                                        <asp:Label ID="lblSecuencia" runat="server" Text="" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                        <asp:TextBox ID="txtSecuencia" runat="server" CssClass="col-5" placeholder="Ej: 3279" BackColor="#FFFF66"></asp:TextBox>
                                        <asp:Button ID="btnBuscaSecuencias" runat="server" Text="..." OnClick="btnBuscaSecuencias_Click" />

                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnBuscarSec" runat="server" CssClass="col-10" Text="Buscar" OnClick="btnBuscarSec_Click" />
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnEliminar" Text="Eliminar" CssClass="col-10" runat="server" OnClick="btnEliminar_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-10">
                                <asp:Label ID="lblMensaje" runat="server" Text="" Font-Size="14px" Font-Bold="true"></asp:Label>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="PanelFecha" runat="server" Height="150px" Width="100%">
                            <div class="col-10 flex flex-wrap flex-wrap flex-just-center flex-align-items-center">
                                <div class="col-5 flex flex-wrap flex-just-center flex-align-items-center">
                                    <div id="dvBuscaAhorro" class="modal">
                                        <div class="modal-container col-5">
                                            <div class="modal-header" id="Div2">
                                                <div>
                                                    <h2>Busqueda de Cargas por Coactivas</h2>
                                                </div>
                                            </div>

                                            <div class="modal-content">

                                                <div class="col-10 flex flex-wrap flex-just-center">
                                                    <input id="btnCancel3" value="Cerrar" type="button" class="botonesFormularios" style="display: none" />
                                                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                                                        <div class="col-5 flex flex-wrap flex-just-center flex-align-items-center">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label2" runat="server" Text="FECHA INICIAL: "></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-4"></asp:TextBox>
                                                                <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                                                                </asp:CalendarExtender>
                                                                <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                                                <asp:MaskedEditExtender ID="txtFechaInicial_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial">
                                                                </asp:MaskedEditExtender>
                                                            </div>
                                                        </div>
                                                        <div class="col-5 flex flex-wrap flex-just-center flex-align-items-center">
                                                            <div class="col-2">
                                                                <asp:Label ID="Label3" runat="server" Text="FECHA FINAL : "></asp:Label>
                                                            </div>
                                                            <div class="col-8">
                                                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-4"></asp:TextBox>
                                                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaFinal">
                                                                </asp:CalendarExtender>
                                                                <asp:Image ID="Image2" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                                                <asp:MaskedEditExtender ID="txtFechaFinal_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal">
                                                                </asp:MaskedEditExtender>
                                                            </div>
                                                        </div>

                                                    </div>


                                                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                                        <div class="col-3 caja">
                                                            <asp:Button ID="btnBuscarFec" runat="server" CssClass="col-10" Text="Buscar" OnClick="btnBuscarFec_Click" />
                                                        </div>
                                                        <div class="col-3 caja">
                                                            <asp:Button ID="btnBuscarFec_cerrar" runat="server" CssClass="col-10" Text="Cerrar" OnClick="btnBuscarFec_cerrar_Click" />
                                                        </div>
                                                    </div>

                                                    <div class="col-10">
                                                        <asp:UpdatePanel ID="UpdatePanel55" runat="server">
                                                            <ContentTemplate>
                                                                <asp:Panel ID="Panel3c" runat="server" CssClass="tablaFija" Height="300px" ScrollBars="Vertical">
                                                                    <asp:GridView ID="grdBusquedaCargasFechas" AutoGenerateColumns="false" CssClass="table" Width="100%" EmptyDataText="No se ha encontrado ninguna carga..."
                                                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdBusquedaCargasFechas_RowCommand">
                                                                        <Columns>
                                                                            <asp:TemplateField HeaderText="Num. Secuencia">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblNumSecgrdBusquedaCargas" Text='<%#Eval("num_sec") %>' runat="server"></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="Fecha">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblFecgrdBusquedaCargas" Text='<%# Convert.ToDateTime( Eval("fecha_registro")).ToShortDateString() %>' runat="server"></asp:Label>

                                                                                </ItemTemplate>
                                                                                <ItemStyle HorizontalAlign="Center" />
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="Valor Total">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblValorgrdBusquedaCargas" Text='<%#Eval("valorCargado") %>' runat="server"></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="Procesado">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblProcesadogrdBusquedaCargas" Text='<%#Eval("procesado") %>' runat="server"></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="Usuario">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblusuCargagrdBusquedaCargas" Text='<%#Eval("usuario_carga") %>' runat="server"></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </asp:Panel>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                </div>

                            </div>

                        </asp:Panel>
                    </div>
                </div>
                <div class="col-6 caja">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-10 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label7" runat="server" Text="Datos importados : Secuencia Nro." ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                <asp:Label ID="lblNumSecuencia" runat="server" Text="Label"></asp:Label>
                            </div>
                            <div id="divScrollDatos" onscroll="saveScrollPosDatos();" class="tablaFija" style="height: 250px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                <asp:GridView ID="grdDatosImpor" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%"
                                    AutoGenerateColumns="False" EmptyDataText="No hay datos cargados." OnRowCommand="grdDatosImpor_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Secuencia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSecuenciaGRDDatosImport" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"num_sec") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fecha">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaGRDDatosImport" runat="server" Text='<%# Convert.ToDateTime( Eval("fecha_registro")).ToShortDateString() %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Num.Identificacion">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIdentificaGRDDatosImport" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"identificacion") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nombres">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreGRDDatosImport" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Valor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorCarGRDDatosImport" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"valor_Cargado") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Valor a Bloquear">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorBloGRDDatosImport" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"valor_bloqueado") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Saldo Pendiente">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorPenGRDDatosImport" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"valor_pendiente") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Procesado">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProcesadoGRDDatosImport" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"procesado") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                    </Columns>
                                </asp:GridView>

                            </div>
                        </div>
                        <div>
                            <asp:Label ID="Label6" runat="server" Text="Total Valor Importado $ : "></asp:Label>
                            <asp:Label ID="lbltotalimportado" runat="server" Text=""></asp:Label>
                            <asp:Label ID="Label8" runat="server" Text="Total Valor a Bloquear $ : "></asp:Label>
                            <asp:Label ID="lbltotalbloquear" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="col-10 caja">
                            <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical">
                                <asp:GridView ID="grddetalleSubCtas" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                    AutoGenerateColumns="False" EmptyDataText="No hay datos cargados." Width="100%">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Producto">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProdgrddetalleSubCtas" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion_producto") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Num.Cuenta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCtagrddetalleSubCtas" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cuen_numero_cuenta") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Valor Disponible">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorDisgrddetalleSubCtas" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cuen_saldo_disponible") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Valor Bloqueado">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorBlogrddetalleSubCtas" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"valor") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Info. Bloquedo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInfoBlogrddetalleSubCtas" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"instrucciones_especiales") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImportarC1" />
            <asp:PostBackTrigger ControlID="btnImportarC2" />
            <asp:PostBackTrigger ControlID="btnFormato" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
