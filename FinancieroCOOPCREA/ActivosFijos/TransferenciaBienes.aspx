<%@ Page Language="C#" Title="Transferencia de Bienes" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="TransferenciaBienes.aspx.cs" Inherits="ActivosFijos_TransferenciaBienes" UICulture="es" Culture="es-MX" %>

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
            setScrollPosListaBienesCab();
            setScrollPosListaBienesDet();
            setScrollPosListaTransferencias();
        }

        function saveScrollPosListaBienesCab() {
            try {
                document.getElementById("<%=scrollPosListaBienesCab.ClientID%>").value = document.getElementById("divListaBienesCab").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosListaBienesCab() {
            try {
                document.getElementById("divListaBienesCab").scrollTop = document.getElementById("<%=scrollPosListaBienesCab.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosListaBienesDet() {
            try {
                document.getElementById("<%=scrollPosListaBienesDet.ClientID%>").value = document.getElementById("divListaBienesDet").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosListaBienesDet() {
            try {
                document.getElementById("divListaBienesDet").scrollTop = document.getElementById("<%=scrollPosListaBienesDet.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosListaTransferencias() {
            try {
                document.getElementById("<%=scrollPosListaTransferencias.ClientID%>").value = document.getElementById("divListaTransferencias").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosListaTransferencias() {
            try {
                document.getElementById("divListaTransferencias").scrollTop = document.getElementById("<%=scrollPosListaTransferencias.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosListaBienesCab" name="scrollPosListaBienesCab" value="0" runat="server" />
    <input type="hidden" id="scrollPosListaBienesDet" name="scrollPosListaBienesDet" value="0" runat="server" />
    <input type="hidden" id="scrollPosListaTransferencias" name="scrollPosListaTransferencias" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Transferencia de Bienes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" Height="430px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="TRANSFERENCIA">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                            <div class="caja col-5 ">
                                <div class="col-10">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label2" runat="server" Text="Cabecera" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>
                                    <div id="divListaBienesCab" onscroll="saveScrollPosListaBienesCab();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                        <asp:GridView ID="grdListaBienesCab" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdListaBienesCab_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="# Documento">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroDocumentoGRDBIECAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AB_DOCUMENTO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="# Solcitud">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumeroSolicitudGRDBIECAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SOLICITUD")%> '></asp:Label>
                                                        <asp:Label ID="lblIDGRDBIECAB" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaGRDBIECAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AB_FECHA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Sucursal">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoSucursalGRDBIECAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SUCURSAL")%> '></asp:Label>
                                                        <asp:Label ID="lblDecripSucursalGRDBIECAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion_sucursal")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Departamento">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoDepartamentoGRDBIECAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_CODIGO")%> '></asp:Label>
                                                        <asp:Label ID="lblDescripDepartamentoGRDBIECAB" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "dep_descripcion")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="detalle" Text="Ver Detalle" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div class="col-10">
                                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label3" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div id="divListaBienesDet" onscroll="saveScrollPosListaBienesDet();" class="tablaFija" style="height: 180px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                        <asp:GridView ID="grdListaBienesDet" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtObsGRD" runat="server" Enabled="false"></asp:TextBox>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Left" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Código Bien">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoBienGRDBIEDet" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionBienGRDBIEDet" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDBIEDet" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ab_observaciones")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorGRDBIEDet" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ab_valor")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>

                            <div class="col-4 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label4" runat="server" Text="Usuario Destino" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label5" runat="server" Text="Departamentos:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoDepartamento" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlDepartamentos" CssClass="col-5" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartamentos_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label6" runat="server" Text="Usuarios:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoUsuario" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlUsuarios" CssClass="col-5" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuarios_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label7" runat="server" Text="Sucursales:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodigoSucursal" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlSucursales" CssClass="col-5" AutoPostBack="true" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="col-1 caja">
                                <div class="col-10 caja">
                                    <asp:Button ID="brnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="brnNuevo_Click" />
                                </div>
                                <div class="col-10 caja">
                                    <asp:Button ID="btnTransferir" runat="server" CssClass="col-10" Text="Transferir" OnClick="btnTransferir_Click" />
                                </div>
                            </div>

                            <div style="display: none">
                                <asp:Label ID="lblNumeroREGGRDCAB" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoSucursal" runat="server"></asp:Label>
                                <asp:Label ID="lblNumeroSolicitud" runat="server"></asp:Label>
                                <asp:Label ID="lblID" runat="server"></asp:Label>
                                <asp:Label ID="lblNumeroDocumento" runat="server"></asp:Label>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="ACEPTAR TRANSFERENCIA">
                    <ContentTemplate>
                        <div id="divListaTransferencias" onscroll="saveScrollPosListaTransferencias();" class="tablaFija" style="height: 350px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdTransferencias" AutoGenerateColumns="false" CssClass="table" Width="100%" EmptyDataText="No se ha encontrado ningun registro..." 
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowDataBound="grdTransferencias_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="ESTADOS">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlEstadosGRD" AppendDataBoundItems="true" runat="server"></asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtObsGRD" runat="server" Enabled="true"></asp:TextBox>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="# Documento">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroDocumentoGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AB_DOCUMENTO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Solicitud">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroSolicitudGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SOLICITUD")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIDGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Bien">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBienCodigoGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                            <asp:Label ID="lblBienDescripcionGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "bie_descripcion")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_INGRESO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Usuario Origen">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoUsuarioGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                            <asp:Label ID="lblNombreUsuarioGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombres_usuario_ori")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Departamento Origen">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoDepartamentoGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_CODIGO_ORI")%> '></asp:Label>
                                            <asp:Label ID="lblNombreDepartamentoGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "dep_descripcion_ori")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sucursal Origen">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSucursalGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_sucursal_ori")%> '></asp:Label>
                                            <asp:Label ID="lblNombreSucursalGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion_sucursal_ori")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Departamento Destino">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoDepartamentoDesGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "dep_codigo_trans")%> '></asp:Label>
                                            <asp:Label ID="lblNombreDepartamentoDesGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "dep_descripcion_des")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sucursal Destino">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSucursalDesGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_sucursal_trans")%> '></asp:Label>
                                            <asp:Label ID="lblNombreSucursalDesGRDTRAN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion_sucursal_des")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="col-10 flex flex-just-center" style="margin-top:5px">
                            <div class="col-2 caja">
                                <asp:Button ID="btnAceptarTrans" runat="server" Text="Aceptar Transferencia" CssClass="col-10" OnClick="btnAceptarTrans_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
