<%@ Page Language="C#" Title="Mantenimiento y asignacion subclasificación activos fijos " MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ActCreacionAsignacionSubclaAct.aspx.cs" Inherits="ActivosFijos_ActCreacionAsignacionSubclaAct" UICulture="es" Culture="es-MX" %>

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
            setScrollPosDatosSolicitud();
            setScrollPosDatosSubcla();
        }

        function saveScrollPosDatosSolicitud() {
            try {
                document.getElementById("<%=scrollPosDatosSolicitud.ClientID%>").value = document.getElementById("divDatosSolicitud").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDatosSolicitud() {
            try {
                document.getElementById("divDatosSolicitud").scrollTop = document.getElementById("<%=scrollPosDatosSolicitud.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //******************

        //******************
        function saveScrollPosDatosSubcla() {
            try {
                document.getElementById("<%=scrollPosDatosSubcla.ClientID%>").value = document.getElementById("divDatosSubcla").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDatosSubcla() {
            try {
                document.getElementById("divDatosSubcla").scrollTop = document.getElementById("<%=scrollPosDatosSubcla.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //******************

        //******************
        function saveScrollPosDatosSubclaAsig() {
            try {
                document.getElementById("<%=scrollPosDatosSubclaAsig.ClientID%>").value = document.getElementById("divDatosSubclaAsig").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDatosSubclaAsig() {
            try {
                document.getElementById("divDatosSubclaAsig").scrollTop = document.getElementById("<%=scrollPosDatosSubclaAsig.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosDatosSolicitud" name="scrollPosDatosSolicitud" value="0" runat="server" />
    <input type="hidden" id="scrollPosDatosSubcla" name="scrollPosDatosSubcla" value="0" runat="server" />
    <input type="hidden" id="scrollPosDatosSubclaAsig" name="scrollPosDatosSubclaAsig" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <asp:TabContainer ID="TabContainer1" runat="server" Height="440px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="MANTENIMIENTO SUBCLASIFICACIÓN">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label1" runat="server" Text="Código: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblCodigoSubcla" runat="server" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label2" runat="server" Text="Descripción: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtDescripcionSubcla" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label3" runat="server" Text="Esatdo: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:DropDownList ID="ddlEstadoSubcla" CssClass="col-3" runat="server">
                                            <asp:ListItem Selected="True" Value="A">Activo</asp:ListItem>
                                            <asp:ListItem Value="I">Inactivo</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-5 caja">
                                <div id="divDatosSolicitud" onscroll="saveScrollPosDatosSolicitud();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdListaSubclasificacion" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdListaSubclasificacion_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoGRDLISTSUBCLA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SUBCLA_ACTIVOS")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionGRDLISTSUBCLA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoGRDLISTSUBCLA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                    </ContentTemplate>
                </asp:TabPanel>
                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="ASIGNACIÓN A CUENTAS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">

                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label4" runat="server" Text="Lista Subclasificación" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div id="divDatosSubcla" onscroll="saveScrollPosDatosSubcla();" class="tablaFija" style="height: 100px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdListaSubclaAsig" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdListaSubclaAsig_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoGRDLISTSUBCLAASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SUBCLA_ACTIVOS")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionGRDLISTSUBCLAASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                        </Columns>
                                    </asp:GridView>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label6" runat="server" Text="Subclasificación: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblCodigoSubclaAsig" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                        <asp:Label ID="lblDescripcionSubclaAsig" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 10px">
                                    <asp:Label ID="Label8" runat="server" Text="Cuentas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:10px">
                                    <div class="col-3">
                                        <asp:Label ID="Label11" runat="server" Text="Tipo Busqueda" Style="border-bottom: 1px solid #c2c2c2"></asp:Label>
                                        <br />
                                        <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" runat="server" Style="margin-top: 5px">
                                            <asp:ListItem Selected="True" Value="COD">Por Código</asp:ListItem>
                                            <asp:ListItem Value="DES">Por Descripción</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div class="col-3">
                                        <asp:TextBox ID="txtCodigoDescripcion" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-10">
                                        <asp:Panel ID="Panel1" CssClass="tablaFija" ScrollBars="Vertical" Height="100px" runat="server">
                                            <asp:GridView ID="grdCuentas" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdCuentas_RowCommand" runat="server">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Cue. Código">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCueCodigoGRDCUE" Text='<%# Bind ("CUE_CODIGO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Descripción">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCueDescripcionGRDCUE" Text='<%# Bind ("GB_DESCRIPCION") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Vida Util">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblGbVidaGRDCUE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VIDA_UTIL") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tip.Vida Util">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoVidaUtilGRDCUE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_VIDA_UTIL") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label5" runat="server" Text="Número Cuenta:"></asp:Label>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="lblNumCuentaPlan" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div class="col-5">
                                        <asp:Label ID="lblNomCuentaPlan" CssClass="col-10 txt-medium" ForeColor="#000066" Font-Bold="true" ReadOnly="true" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                    <div class="col-2">
                                        <asp:Label ID="Label7" runat="server" Text="Orden:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtOrdenPresentacion" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnNuevoAsignacion" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoAsignacion_Click" />
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGuardarAsignacion" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarAsignacion_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-5 caja">
                                <div id="divDatosSubclaAsig" onscroll="saveScrollPosDatosSubclaAsig();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdSubclaAsignados" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdSubclaAsignados_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoGRDSUBCLAASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SUBCLA_ACTIVOS")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionSubclaGRDSUBCLAASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cuenta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCuentaGRDSUBCLAASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_CODIGO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción cuenta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionCuentaGRDSUBCLAASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Orden" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblOrdenGRDSUBCLAASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ORDEN")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <%--<asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />--%>

                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
