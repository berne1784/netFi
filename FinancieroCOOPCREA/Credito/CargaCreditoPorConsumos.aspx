<%@ Page Title="Carga de Créditos por Consumo" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CargaCreditoPorConsumos.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        $(document).ready(function () {
            tablaFija();
        });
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
            setScrollPosDatos();
            setScrollPosDetalle();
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
        //*******************************************

        //*******************************************
        function saveScrollPosDetalle() {
            try {
                document.getElementById("<%=scrollPosDetalle.ClientID%>").value = document.getElementById("divScrollDetalle").scrollTop;
                }
                catch (ex) { };
            }
            function setScrollPosDetalle() {
                try {
                    document.getElementById("divScrollDetalle").scrollTop = document.getElementById("<%=scrollPosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }


    </script>
    <input type="hidden" id="scrollPosDatos" name="scrollPosDatos" value="0" runat="server" />
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Carga de Créditos por Consumo" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label6" runat="server" Text="Carga de Archivos" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>
                    <div class="col-10 caja" style="margin-top: 5px">
                        <asp:FileUpload ID="flieUpArchivos" CssClass="col-10" runat="server" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdCargarArchivo" CssClass="col-10" runat="server" OnClick="cmdCargarArchivo_Click" Text="Cargar El Archivo" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="cmdGenerarTra" runat="server" CssClass="col-10" OnClick="cmdGenerarTra_Click" Text="Generar Creditos" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="col-10" OnClick="btnActualizar_Click" />
                    </div>

                    <div class="col-10 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label4" runat="server" Text="Eliminar Carga" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                            <asp:Label ID="Label5" runat="server" Text="Codigo:"></asp:Label>
                            <asp:Label ID="lblEliminar" runat="server"></asp:Label>
                        </div>

                        <div class="col-10 caja" style="margin-top: 5px">
                            <asp:Button ID="cmdEliminar" CssClass="col-10" runat="server" OnClick="cmdEliminar_Click" Text="Eliminar" />
                        </div>
                    </div>
                </div>
                <div class="col-8 caja">
                    <div class="col-10 flex flex-wrap" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Eliminación de Cargas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollDatos" onscroll="saveScrollPosDatos();" class="tablaFija" style="height: 165px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdDatos" runat="server" EmptyDataText="No se ha encontrado ningun registro..." AutoGenerateColumns="False" Width="100%" OnRowCommand="grdDatos_RowCommand"
                                CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue">
                                <Columns>
                                    <asp:TemplateField HeaderText="Num. Arch.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumArc" runat="server" Text='<%# Eval("NUM_REP") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="fecha_registro" HeaderText="Fecha Carga" />
                                    <asp:BoundField DataField="concepto" HeaderText="Concepto" />
                                    <asp:ButtonField CommandName="eliminar" Text="Seleccionar" />
                                </Columns>
                                <SelectedRowStyle BackColor="Yellow" />
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px; border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Detalle" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 165px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdDatosDetalle" runat="server" AutoGenerateColumns="False" OnRowCommand="grdDatos_RowCommand"
                                Width="100%" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue">
                                <Columns>
                                    <asp:BoundField DataField="NUM_SEC" HeaderText="# Sec." />
                                    <asp:BoundField DataField="CODIGO_SOCIO" HeaderText="Codigo Socio" />
                                    <asp:BoundField DataField="NOMBRES" HeaderText="Nombres" />
                                    <asp:BoundField DataField="MCLI_NUMERO_ID" HeaderText="Ced Cliente" />
                                    <asp:BoundField DataField="CUEN_NUMERO_CUENTA" HeaderText="Num Cuenta" />
                                    <asp:BoundField DataField="VALOR" HeaderText="Valor" />
                                    <asp:BoundField DataField="ESTADO" HeaderText="Estado" />
                                    <asp:BoundField DataField="CONCEPTO" HeaderText="Concepto" />
                                    <asp:BoundField DataField="TIPO" HeaderText="Tipo" />
                                    <asp:BoundField DataField="FECHA_PAGO" HeaderText="Fecha Pago" />

                                    <%--<asp:BoundField DataField="NUMERO_CREDITO" HeaderText="Numero Cred." />--%>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdCargarArchivo" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

