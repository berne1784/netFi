<%@ Page Title="Carga Masiva" Language="C#" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="CargadeArchivos.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
   <%-- <script type="text/javascript">
    function showLoading() {
        document.getElementById('loadingMessage').style.display = 'block';
    }
    </script>--%>

    <script>
        // Función para mostrar el loading overlay
        function mostrarLoading() {
            document.getElementById('loadingOverlay').style.display = 'flex';
        }
    </script>

        <style type="text/css">
        
        .loading-overlay {
        display: none; /* Inicialmente oculto */
        position: fixed;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background-color: rgba(0, 0, 0, 0.5); /* Fondo semi-transparente */
        z-index: 9999; /* Asegúrate de que esté por encima de todo */
        justify-content: center;
        align-items: center;
    }

    /* El spinner que se ve mientras se espera */
    .spinner {
        border: 4px solid #f3f3f3; /* Color del fondo */
        border-top: 4px solid #3498db; /* Color del spinner */
        border-radius: 50%;
        width: 50px;
        height: 50px;
        animation: spin 2s linear infinite;
    }

    /* Animación de rotación del spinner */
    @keyframes spin {
        0% { transform: rotate(0deg); }
        100% { transform: rotate(360deg); }
    }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Carga Masiva" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-8 caja">
                    <div class="col-10">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                            <asp:Label ID="Label4" runat="server" Text="Cabecera" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div style="width: 100%; height: 165px; overflow: scroll;">

                            <asp:GridView ID="grdDatos" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="grdDatos_RowCommand" CssClass="table"
                                HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue">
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

                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                            <asp:Label ID="Label5" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div style="width: 100%; height: 165px; overflow: scroll;">
                            <asp:GridView ID="grdDatosDetalle" runat="server" AutoGenerateColumns="False" OnRowCommand="grdDatos_RowCommand" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue">
                                <Columns>
                                    <asp:BoundField DataField="CODIGO_SOCIO" HeaderText="Codigo Socio" />
                                    <asp:BoundField DataField="MCLI_NUMERO_ID" HeaderText="Ced Cliente" />
                                    <asp:BoundField DataField="CUEN_NUMERO_CUENTA" HeaderText="Num Cuenta" />
                                    <asp:BoundField DataField="VALOR" HeaderText="Valor" />
                                    <asp:BoundField DataField="CONCEPTO" HeaderText="Concepto" />
                                    <asp:BoundField DataField="TIPO" HeaderText="Tipo" />
                                    <asp:BoundField DataField="FECHA_PAGO" HeaderText="Fecha Pago" />
                                    <asp:BoundField DataField="CODIGO_PRODUCTO" HeaderText="Producto" />
                                    <asp:BoundField DataField="CODIGO_TRANSACCION" HeaderText="Transaccion" />
                                    <asp:BoundField DataField="CODIGO_CONCEPTO" HeaderText="Cod Concepto" />
                                    <asp:BoundField DataField="CHECK_PERMANENTE" HeaderText="Ch Per" />
                                    <%--<asp:BoundField DataField="NUMERO_CREDITO" HeaderText="Numero Cred." />--%>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-2 caja">
                    <div class="col-10">
                        <asp:FileUpload CssClass="col-10" ID="flieUpArchivos" runat="server" />
                    </div>
                    <div class="col-10 caja" style="margin-top: 5px">
                       <%--<asp:Button ID="cmdCargarArchivo" runat="server" CssClass="col-10 bg-blue-horizon" OnClick="cmdCargarArchivo_Click" Text="Cargar El Archivo" OnClientClick="this.disabled = true ; this.value='Cargando...';" UseSubmitBehavior="false" />--%> 
                        <asp:Button ID="cmdCargarArchivo" runat="server" CssClass="col-10 bg-blue-horizon" OnClick="cmdCargarArchivo_Click" Text="Cargar El Archivo" OnClientClick="mostrarLoading();" UseSubmitBehavior="false" />
                    </div>
                    <%--<div id="loadingMessage" style="display:none; color:blue; font-weight:bold;">
                        Cargando archivo, por favor espera...
                    </div>--%>
                    <div id="loadingOverlay" class="loading-overlay">
                        <div class="spinner"></div>
                    </div>
                    <div class="col-10 caja" style="margin-top: 5px">
                        <asp:Button ID="cmdGenerarTra" CssClass="col-10  bg-blue-horizon" runat="server" OnClick="cmdGenerarTra_Click" Text="Generar Transacciones" OnClientClick="mostrarLoading();" UseSubmitBehavior="false" />
                    </div>
                    <div class="col-10 caja" style="margin-top: 5px">
                        <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" CssClass="col-10" />
                    </div>

                    <div class="col-10" style="margin-top: 10px; border-bottom:1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Eliminar Carga" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-5">
                            <asp:Label ID="Label3" runat="server" Text="Código:"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:Label ID="lblEliminar" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </di>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <div class="col-10 caja">
                                <asp:Button ID="cmdEliminar" runat="server" OnClick="cmdEliminar_Click" CssClass="col-10 bg-desire" Text="Eliminar" OnClientClick="this.disabled = true ; this.value='Eliminando...';" UseSubmitBehavior="false" />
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

