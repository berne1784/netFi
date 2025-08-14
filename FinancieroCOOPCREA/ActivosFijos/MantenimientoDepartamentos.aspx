<%@ Page Language="C#" Title="Mantenimiento de Departementos" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoDepartamentos.aspx.cs" Inherits="ActivosFijos_MantenimientoDepartamentos" UICulture="es" Culture="es-MX" %>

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
            setScrollPosDepartamentos();
        }
        //*******************************
        function saveScrollPosDepartamentos() {
            try {
                document.getElementById("<%=scrollPosDepartamentos.ClientID%>").value = document.getElementById("divDepartamentos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDepartamentos() {
            try {
                document.getElementById("divDepartamentos").scrollTop = document.getElementById("<%=scrollPosDepartamentos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************
    </script>
    <input type="hidden" id="scrollPosDepartamentos" name="scrollPosDepartamentos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap">
                <div class="col-10 flex flex-just-center">
                        <asp:Label ID="Label1" runat="server" Text="Mantenimiento de Departamentos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Código: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodDepartamento" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Descripción: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top:5px; border-bottom:1px solid #c2c2c2">
                        <asp:Label ID="Label6" runat="server" Text="Ingreso de Ubicaciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-6">
                            <asp:TextBox ID="txtDescripcionUbicacion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" CssClass="col-10" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" CssClass="tablaFija" Height="150px">
                            <asp:GridView ID="grdUbicaciones" CssClass=" table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" 
                                OnRowCommand="grdUbicaciones_RowCommand" AutoGenerateColumns="false" Width="100%" 
                                EmptyDataText="No se ha encontrado ninguna ubicación..." runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRDUBIC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ubic_codigo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDUBIC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ubic_descripcion") %>'></asp:Label>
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

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja" id="divbtnRegresar" runat="server">
                            <asp:Button ID="btnRegresar" runat="server" Text="Regresar" OnClick="btnRegresar_Click" Visible="false" CssClass="col-10 bg-orange-hibiscus" />
                        </div>
                    </div>

                    <div style="display:none">
                        <asp:Label ID="lblNEWUbic" runat="server"></asp:Label>
                        <asp:Label ID="lblNumeroGRID" runat="server"></asp:Label>
                    </div>
                    
                </div>
                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                        <asp:Label ID="Label5" runat="server" Text="Depatamentos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10" style="margin-top: 5px">
                        <div id="divDepartamentos" onscroll="saveScrollPosDepartamentos();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdDepartamentos" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" OnRowCommand="grdDepartamentos_RowCommand" EmptyDataText="No hay Datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod. Dep.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodDepGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEP_CODIGO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Des. Dep.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDesDepGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEP_DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Emp." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodEmpGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                        <ItemStyle ForeColor="Red" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblSolicitud" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
