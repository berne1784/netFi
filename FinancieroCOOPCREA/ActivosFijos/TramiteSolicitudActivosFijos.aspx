<%@ Page Language="C#" Title="Tramite Solicitud Activos Fijos" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="TramiteSolicitudActivosFijos.aspx.cs" Inherits="ActivosFijos_TramiteSolicitudActivosFijos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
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
            setScrollPosDetalle();
            setScrollPosAsignacionActivosDet();
            setScrollPosBienesRechazados();
            setScrollPosBienesDevCab();
            setScrollPosBienesDevDetalle();
        }

        function saveScrollPosDetalle() {
            try {
                document.getElementById("<%=scrollPosDetalle.ClientID%>").value = document.getElementById("divDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalle() {
            try {
                document.getElementById("divDetalle").scrollTop = document.getElementById("<%=scrollPosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosAsignacionActivosDet() {
            try {
                document.getElementById("<%=scrollPosAsignacionActivosDet.ClientID%>").value = document.getElementById("divAsignacionActivosDet").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosAsignacionActivosDet() {
            try {
                document.getElementById("divAsignacionActivosDet").scrollTop = document.getElementById("<%=scrollPosAsignacionActivosDet.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosBienesRechazados() {
            try {
                document.getElementById("<%=scrollPosBienesRechazados.ClientID%>").value = document.getElementById("divBienesRechazados").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienesRechazados() {
            try {
                document.getElementById("divBienesRechazados").scrollTop = document.getElementById("<%=scrollPosBienesRechazados.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosBienesDev() {
            try {
                document.getElementById("<%=scrollPosBienesDev.ClientID%>").value = document.getElementById("divBienesDev").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienesDev() {
            try {
                document.getElementById("divBienesDev").scrollTop = document.getElementById("<%=scrollPosBienesDev.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosBienesDevCab() {
            try {
                document.getElementById("<%=scrollPosBienesDevCab.ClientID%>").value = document.getElementById("divBienesDevCab").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienesDevCab() {
            try {
                document.getElementById("divBienesDevCab").scrollTop = document.getElementById("<%=scrollPosBienesDevCab.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosBienesDevDetalle() {
            try {
                document.getElementById("<%=scrollPosBienesDevDetalle.ClientID%>").value = document.getElementById("divBienesDevDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienesDevDetalle() {
            try {
                document.getElementById("divBienesDevDetalle").scrollTop = document.getElementById("<%=scrollPosBienesDevDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <input type="hidden" id="scrollPosAsignacionActivosDet" name="scrollPosAsignacionActivosDet" value="0" runat="server" />
    <input type="hidden" id="scrollPosBienesRechazados" name="scrollPosBienesRechazados" value="0" runat="server" />
    <input type="hidden" id="scrollPosBienesDev" name="scrollPosBienesDev" value="0" runat="server" />
    <input type="hidden" id="scrollPosBienesDevCab" name="scrollPosBienesDevCab" value="0" runat="server" />
    <input type="hidden" id="scrollPosBienesDevDetalle" name="scrollPosBienesDevDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server"/>
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Asignación de Activos Bienes de Control" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="ASIGNACIÓN DE ACTIVOS Y BIENES DE CONTROL">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-just-center">
                                    <div class="col-5">
                                        <asp:RadioButtonList ID="rblActivosBienesControl" AutoPostBack="true" RepeatDirection="Horizontal" CssClass="txt-small col-10" OnSelectedIndexChanged="rblActivosBienesControl_SelectedIndexChanged" TextAlign="Right" runat="server">
                                            <asp:ListItem Selected="True" Value="A">Activos</asp:ListItem>
                                            <asp:ListItem Value="B">Bienes de Control</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div id="divDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                    <asp:GridView ID="grDetalleSolicitud" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No existe detalle..."
                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grDetalleSolicitud_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="# Solicitud">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroSolicitudGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SOLICITUD")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Id" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIdGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Departamento">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoDepartamentoGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_CODIGO")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionDepartamentoGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuarioGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USUARIO_DESTINO")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionUsuarioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_NOMBRES")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Bienes">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoBienServicioGRDDEP" Visible="true" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "GB_CODIGO")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionBienServicioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "GB_DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cantidad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCantidadGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CANTIDAD_ENTREGA")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Prioridad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPrioridadGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "PRIORIDAD")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionPrioridadGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_PRIORIDAD")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="selecionar" Text="Seleccionar" />
                                        </Columns>
                                    </asp:GridView>

                                    <asp:GridView ID="grdListaBienesControl" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white" Width="100%"
                                        EmptyDataText="No se ha encontrado ningun registro..." runat="server" OnRowCommand="grdListaBienesControl_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoBienGRDBIECON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionBienGRDBIECON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtDescripcionBienGRDBIECON" TextMode="MultiLine" Height="50px" CssClass="col-5" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <%--<asp:ButtonField CommandName="agregar" Text="Agregar" />--%>
                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label2" runat="server" Text="# Solicitud: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:Label ID="lblNumeroSolicitud" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        <asp:Label ID="lblNumeroID" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-1">
                                        <asp:Label ID="Label12" runat="server" Text="Usuario:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtCodigoUsuarioAsigna" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlUsuariosAsigna" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuariosAsigna_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                
                                    <div class="col-1">
                                        <asp:Label ID="Label11" runat="server" Text="Proceso:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtCodigoDepartamentoAsig" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlDepartamentoAsigna" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartamentoAsigna_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-1">
                                        <asp:Label ID="Label13" runat="server" Text="Agencia:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtCodSucAc" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlSucursalAct" CssClass="col-7" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursalAct_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                    <div class="col-1">
                                        <asp:Label ID="Label3" runat="server" Text="Cantidad"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:Label ID="lblCantidad" runat="server" CssClass="col-10 flex flex-just-center txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                        <asp:Label ID="lblAuxCantidad" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>

                                <div id="divDatosActivos" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-1">
                                        <asp:Label ID="Label5" runat="server" CssClass="col-10" Text="Activo"></asp:Label>
                                    </div>
                                    <div class="col-9">
                                        <asp:TextBox ID="txtCodigoActivo" AutoPostBack="true" OnTextChanged="txtCodigoActivo_TextChanged" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlActivos" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlActivos_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div id="divObservacionesActivos" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label4" Visible="false" runat="server" Text="Observaciones"></asp:Label>
                                    </div>
                                    <div class="col-6">
                                        <asp:TextBox ID="txtObservaciones" Visible="false" CssClass="col-9 flex flex-just-center" TextMode="MultiLine" Height="30px" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnAgregar" CssClass="col-10" OnClick="btnAgregar_Click" runat="server" Text="Agregar" />
                                    </div>
                                    <div style="display: none">
                                        <asp:Label ID="lblNewDetalle" runat="server"></asp:Label>
                                        <asp:Label ID="lblNumeroGRID" runat="server"></asp:Label>

                                        <asp:Label ID="lblObservacionesBC" runat="server"></asp:Label>
                                        <asp:Label ID="lblBieCodigoBC" runat="server"></asp:Label>
                                        <asp:Label ID="lblBieDescripBC" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div id="divAsignacionActivosDet" onscroll="saveScrollPosAsignacionActivosDet();" class="tablaFija" style="height: 235px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                    <asp:GridView ID="grdDetalleActivos" AutoGenerateColumns="false" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                        Width="100%" EmptyDataText="No existen registros..." runat="server" OnRowCommand="grdDetalleActivos_RowCommand" OnRowDataBound="grdDetalleActivos_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Solicitud">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumeroSolicitudGRDDETACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SOLICITUD")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ID" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIDGRDDETACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cantidad">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCantidadGRDDETACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CANTIDAD")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuAsigaGRDDETACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO_ASIGNA")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreUsuarioAsigGRDDETACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USUARIO_ASIGNA")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Observaciones" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblObservacionsGRDDETACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Bien" Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBienCodigoGRDDETACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                                    <asp:Label ID="lblBienDescripcionoGRDDETACT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" Visible="false" />
                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                <ItemStyle ForeColor="Red" />
                                            </asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                    </div>

                                    <div class="col-2 caja">
                                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="ASIGNACIÓN DE ACTIVOS Y BIENES DE CONTROL POR DEVOLUCIÓN">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">

                            <div class="col-5 caja">
                                <div class="col-10 flex flex-just-center">
                                    <div class="col-4">
                                        <asp:RadioButtonList ID="rblActivoBienesControlDev" AutoPostBack="true" RepeatDirection="Horizontal" CssClass="txt-small col-10" OnSelectedIndexChanged="rblActivoBienesControlDev_SelectedIndexChanged" runat="server">
                                            <asp:ListItem Selected="True" Value="A">Activos</asp:ListItem>
                                            <asp:ListItem Value="B">Bienes de Control</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="col-10">
                                    <div id="divBienesDevCab" onscroll="saveScrollPosBienesDevCab();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                        <asp:GridView ID="grdBienesDevolucionCab" AutoGenerateColumns="false" CssClass="table" OnRowCommand="grdBienesDevolucionCab_RowCommand"
                                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%" runat="server" EmptyDataText="No se ha encontrado ningun registro...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Documento">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAbDocumentoGRDDEVCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ab_documento")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaGRDDEVCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ab_fecha")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDDEVCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ab_observaciones")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoUsuarioDevuelveGRDDEVCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_usu_devuelve")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Usuario Devuelve">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNombreUsuarioDevuelveGRDDEVCAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombre_usu_devuelve")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-just-end" style="margin-top:5px">
                                    <div class="col-2">
                                        <asp:LinkButton ID="lnkbtnAgregar" runat="server" ForeColor="#000066" CssClass="txt-small" OnClick="lnkbtnAgregar_Click">Agregar todo</asp:LinkButton>                                        
                                    </div>
                                </div>
                                <div id="divBienesDev" onscroll="saveScrollPosBienesDev();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                    <asp:GridView ID="grdBienesDevolucion" AutoGenerateColumns="false" CssClass="table" OnRowDataBound="grdBienesDevolucion_RowDataBound" OnRowCommand="grdBienesDevolucion_RowCommand"
                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No se ha encontrado ningun registro..." Width="100%" runat="server">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Bien Codigo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBienCodigoGRDBIEDEV" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Bien Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBienDescripcionGRDBIEDEV" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBienValorGRDBIEDEV" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VALOR")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="agregar" Text="Agregar" ControlStyle-ForeColor="#000066" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div style="display: none">
                                    <asp:TextBox ID="txtNumeroRegistro" runat="server"></asp:TextBox>
                                    <input id="sNumeroRegistro" type="hidden" />
                                </div>
                            </div>

                            <div class="col-4 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label6" runat="server" Text="Usuario Destino" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label8" runat="server" Text="Usuarios:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoUsuario" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlUsuarios" CssClass="col-5" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuarios_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label9" runat="server" Text="Sucursales:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoSucursal" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlSucursales" CssClass="col-5" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label7" runat="server" Text="Departamentos:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoDepartamento" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlDepartamentos" CssClass="col-5" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartamentos_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label10" runat="server" Text="Observaciones:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtObservacionesAsig" Height="50px" TextMode="MultiLine" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                
                                <div class="col-10 flex flex-just-end" style="margin-top:5px">
                                    <asp:LinkButton ID="lnkbtnEliminarTodo" ForeColor="#cc0000" runat="server" OnClick="lnkbtnEliminarTodo_Click" CssClass="txt-small">Eliminar todo</asp:LinkButton>
                                </div>
                                <div class="col-10">
                                    <div id="divBienesDevDetalle" onscroll="saveScrollPosBienesDevdetalle();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                        <asp:GridView ID="grdDetalleDevolucion" CssClass="table" runat="server" AutoGenerateColumns="false" OnRowCommand="grdDetalleDevolucion_RowCommand"
                                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No se ha encontrado ningun registro..." Width="100%">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Bien Codigo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBienCodigoGRDBIEDEVDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Bien Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBienDescripcionGRDBIEDEVDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBienValorGRDBIEDEVDET" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VALOR")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#cc0000" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>

                            <div class="col-1 caja">
                                <div class="col-10 caja">
                                    <asp:Button ID="btnNuevoAsig" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoAsig_Click"  />
                                </div>

                                <div class="col-10 caja">
                                    <asp:Button ID="btnGuardarAsig" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarAsig_Click" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <div style="display: none">
                <asp:Label ID="lblNumeroRegistro" runat="server" Text="0"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
