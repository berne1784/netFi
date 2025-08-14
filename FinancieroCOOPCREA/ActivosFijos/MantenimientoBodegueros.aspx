<%@ Page Language="C#" Title="Mantenimiento de Bodegueros" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoBodegueros.aspx.cs" Inherits="ActivosFijos_MantenimientoCargos" UICulture="es" Culture="es-MX" %>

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
            setScrollPosUsuarios();
            setScrollPosBodegueros();
        }
        //*******************************
        function saveScrollPosUsuarios() {
            try {
                document.getElementById("<%=scrollPosUsuarios.ClientID%>").value = document.getElementById("divUsuarios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuarios() {
            try {
                document.getElementById("divUsuarios").scrollTop = document.getElementById("<%=scrollPosUsuarios.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosBodegueros() {
            try {
                document.getElementById("<%=scrollPosBodegueros.ClientID%>").value = document.getElementById("divBodegueros").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBodegueros() {
            try {
                document.getElementById("divBodegueros").scrollTop = document.getElementById("<%=scrollPosBodegueros.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************
    </script>
    <input type="hidden" id="scrollPosUsuarios" name="scrollPosUsuarios" value="0" runat="server" />
    <input type="hidden" id="scrollPosBodegueros" name="scrollPosBodegueros" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Mantenimiento de Bodegueros" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label11" runat="server" Text="Usuarios" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divUsuarios" onscroll="saveScrollPosUsuarios();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdUsuarios" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" OnRowCommand="grdUsuarios_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cód. Usuario">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodUsuario" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreUsu" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_USUARIO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cedula">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCedUsu" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USU_CEDULA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cód. Sucursal">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSuc" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cód. Empresa" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEmp" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="ESTADO" HeaderText="Estado" />
                                    <asp:ButtonField CommandName="seleccionar2" Text="Seleccionar">
                                        <HeaderStyle Width="50px" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label12" runat="server" Text="Ingreso de Datos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Código: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodUsu" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Nombre:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNomUsu" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Fecha Inicial:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtFechaIni" runat="server" CssClass="col-2"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Fecha Final:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtFechaFin" runat="server" CssClass="col-2"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Cod. Sucursal: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodSuc" runat="server" CssClass="col-2"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Bodeguero Pricipal:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlBodegueroPrincipal" runat="server">
                                <asp:ListItem Selected="True" Value="0">--Seleccionar--</asp:ListItem>
                                <asp:ListItem Value="S">SI</asp:ListItem>
                                <asp:ListItem Value="N">NO</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Tipo Bodeguero:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlTipoBodeguero" runat="server">
                                <asp:ListItem Selected="True" Value="N">--NO DEFINIDO--</asp:ListItem>
                                <asp:ListItem Value="A">ACTIVOS</asp:ListItem>
                                <asp:ListItem Value="S">SOFTWARE</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                        <asp:Label ID="Label8" runat="server" Text="Bodegueros" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divBodegueros" onscroll="saveScrollPosBodegueros();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdBodegueros" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" 
                                AutoGenerateColumns="False" OnRowCommand="grdBodegueros_RowCommand" EmptyDataText="No hay Datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod. Empresa" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodEmpGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUsuCodGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Usuario">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUsuNomGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombres") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Desde">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaIniGRD" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"BDG_FECHAINI")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Hasta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaFinGRD" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"BDG_FECHAFIN")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Suc." Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodSucGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Bdg.Prin." Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBodegueroPrincipalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"BDG_PRINCIPAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBodegueroTipoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"BDG_TIPO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Bdg.Tipo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBodegueroDescripcionTipoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"BDG_DESCRIPCION_TIPO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">

                                        <HeaderStyle Width="50px" />
                                    </asp:ButtonField>

                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                        <HeaderStyle Width="40px" />
                                        <ItemStyle ForeColor="Red" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div style="display: none">
                        <asp:Label ID="Label7" runat="server" Text="Cod. Empresa:" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodEmp" runat="server" CssClass="EstiloLabel1" Visible="False"></asp:Label>
                        <asp:Label ID="lblSolicitud" runat="server" Visible="False"></asp:Label>
                    </div>
                </div>

                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
