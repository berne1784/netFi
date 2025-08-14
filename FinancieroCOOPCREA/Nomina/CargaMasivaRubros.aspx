<%@ Page Language="C#" Title="Carga Masiva de Rubros" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CargaMasivaRubros.aspx.cs" Inherits="Nomina_CargaMasivaRubros" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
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
<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosTipoRol();
            setScrollPosLstCargas();
            setScrollPosDetalleRubros();
        }

        function saveScrollPosTipoRol() {
            try {
                document.getElementById("<%=scrollPosTipoRol.ClientID%>").value = document.getElementById("divScrollTipoRol").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosTipoRol() {
            try {
                document.getElementById("divScrollTipoRol").scrollTop = document.getElementById("<%=scrollPosTipoRol.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosLstCargas() {
            try {
                document.getElementById("<%=scrollPosLstCargas.ClientID%>").value = document.getElementById("divScrollLstCargas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosLstCargas() {
            try {
                document.getElementById("divScrollLstCargas").scrollTop = document.getElementById("<%=scrollPosLstCargas.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /*****************************************/
        function saveScrollPosDetalleRubros() {
            try {
                document.getElementById("<%=scrollPosDetalleRubros.ClientID%>").value = document.getElementById("divScrollDetalleRubros").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalleRubros() {
            try {
                document.getElementById("divScrollDetalleRubros").scrollTop = document.getElementById("<%=scrollPosDetalleRubros.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosTipoRol" name="scrollPosTipoRol" value="0" runat="server" />
    <input type="hidden" id="scrollPosLstCargas" name="scrollPosLstCargas" value="0" runat="server" />
    <input type="hidden" id="scrollPosDetalleRubros" name="scrollPosDetalleRubros" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Carga Masiva de Rubros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center">
                <div class="col-10 flex flex-wrap">
                    <div class="col-5 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label3" runat="server" Text="Tipo de Rol" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <div id="divScrollTipoRol" onscroll="saveScrollPosTipoRol();" class="tablaFija" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdTipoRol" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." OnRowCommand="grdTipoRol_RowCommand" Width="100%">
                                    <Columns>
                                        <asp:TemplateField HeaderText="T.Rol">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTipoRolGRDTIPOROL" Text='<%# Eval("TIPO_ROL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripcion">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionGRDTIPOROL" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="C.P.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPeriodicidadGRDTIPOROL" Text='<%# Eval("CODIGO_PERIODICIDAD") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Ultimo Rol">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaGRDTIPOROL" Text='<%# Convert.ToDateTime(Eval("FECHA_ULTIMO_ROL")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div style="display: none">
                            <asp:Label ID="lblCodigoTipoRol" runat="server"></asp:Label>
                            <asp:Label ID="lblFechaUltimoRol" runat="server"></asp:Label>
                            <asp:Label ID="lblNumeroSecuencia" runat="server"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="Subir Archivo:"></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:FileUpload ID="fuLoadArchivoExcel" CssClass="col-10" runat="server" />
                            </div>
                            <div class="col-3 caja">
                                <asp:Button ID="btnCargarArchivo" runat="server" Text="CARGAR ARCHIVO" CssClass="col-10" OnClick="btnCargarArchivo_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="col-5 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label4" runat="server" Text="Cargas Realizadas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-10" style="margin-top: 5px">
                            <div id="divScrollLstCargas" onscroll="saveScrollPosLstCargas();" class="tablaFija" style="height: 190px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdListaCargas" AutoGenerateColumns="false" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                    runat="server" OnRowCommand="grdListaCargas_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="# Secuencia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoIngresoGRDCAR" Text='<%# Eval("CODIGO_INGRESO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Rubro">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoRubrosGRDCAR" Text='<%# Eval("RUB_CODIGO") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDescripcionRubrosGRDCAR" Text='<%# Eval("DESCRIPCION_RUBRO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaGRDCAR" Text='<%# Convert.ToDateTime(Eval("FECHA")).ToShortDateString() %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                        <asp:ButtonField CommandName="eliminar" Text="eliminar" ControlStyle-ForeColor="#800000" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label5" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-10" style="margin-top: 5px">
                                <div id="divScrollDetalleRubros" onscroll="saveScrollPosDetalleRubros();" class="tablaFija" style="height: 190px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdDetalleRubros" AutoGenerateColumns="false" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                        runat="server">
                                        <Columns>
                                            <asp:TemplateField HeaderText="# Sec.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoIngresoGRDCARDET" Text='<%# Eval("CODIGO_INGRESO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Empleado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoEmpleadoGRDCAR" Text='<%# Eval("CODIGO_EMPLEADO") %>' runat="server"></asp:Label>
                                                    <asp:Label ID="lblNombreEmpleadoGRDCAR" Text='<%# Eval("NOMBRES_EMPLEADO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGRDCARDET" Text='<%# Eval("VALOR") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaGRDCAR" Text='<%# Convert.ToDateTime(Eval("FECHA")).ToShortDateString() %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnCargarArchivo" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
