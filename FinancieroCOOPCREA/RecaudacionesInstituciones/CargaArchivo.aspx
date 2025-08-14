<%@ Page Language="C#" Title="Carga de Archivos" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="CargaArchivo.aspx.cs" Inherits="RecaudacionesInstituciones_CargaArchivo" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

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
            setScrollPosCargas();
            setScrollPosDatosCargas();
        }

        //************************************************************************************
        function saveScrollPosCargas() {
            try {
                document.getElementById("<%=scrollPosCargas.ClientID%>").value = document.getElementById("divCargas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCargas() {
            try {
                document.getElementById("divCargas").scrollTop = document.getElementById("<%=scrollPosCargas.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //************************************************************************************
        function saveScrollPosDatosCargas() {
            try {
                document.getElementById("<%=scrollPosDatosCargas.ClientID%>").value = document.getElementById("divDatosCargas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDatosCargas() {
            try {
                document.getElementById("divDatosCargas").scrollTop = document.getElementById("<%=scrollPosDatosCargas.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosCargas" name="scrollPosCargas" value="0" runat="server" />
    <input type="hidden" id="scrollPosDatosCargas" name="scrollPosDatosCargas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server"/>

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="CARGA DE ARCHIVO" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 caja">
                <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                    <div class="col-1">
                        <asp:Label ID="Label3" runat="server" Text="Institución:"></asp:Label>
                    </div>
                    <div class="col-2">
                        <asp:TextBox ID="txtCodigoInstitucion" runat="server" CssClass="col-2" Enabled="false"></asp:TextBox>
                        <asp:DropDownList ID="ddlInstitucion" CssClass="col-7" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlInstitucion_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>

                <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                    <div class="col-1">
                        <asp:Label ID="Label2" runat="server" Text="Subir Archivo:"></asp:Label>
                    </div>
                    <div class="col-2">
                        <asp:FileUpload ID="fuLoadArchivoExcel" CssClass="col-10" runat="server" />
                    </div>
                </div>

                <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                    <div class="col-2">
                        <asp:Button ID="btnCargarArchivo" runat="server" Text="CARGAR ARCHIVO" CssClass="col-10" OnClick="btnCargarArchivo_Click" />
                    </div>
                </div>
            </div>

            <div class="col-10 caja">
                <div id="divCargas" onscroll="saveScrollPosCargas();" class="col-10 tablaFija" style="overflow-y: scroll; height: 130px">
                    <asp:GridView ID="grdCargas" AutoGenerateColumns="false" CssClass="table" OnRowCommand="grdCargas_RowCommand"
                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                        Width="100%" runat="server" EmptyDataText="No se ha encontrado ninguna carga...">
                        <Columns>
                            <asp:TemplateField HeaderText="# Carga">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroCargaGRDCARGA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_CARGA") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Ins" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoInsitucionGRDCARGA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_INSTITUCION") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha Carga">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaCargaGRDCARGA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_HORA_SIS") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Concepto">
                                <ItemTemplate>
                                    <asp:Label ID="lblConceptoGRDCARGA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CONCEPTO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:ButtonField CommandName="ver_carga" Text="Seleccionar"></asp:ButtonField>

                            <asp:ButtonField CommandName="eliminar_carga" Text="Eliminar" ItemStyle-ForeColor="#cc3300"></asp:ButtonField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <div class="col-10 caja">
                <div id="divDatosCargas" onscroll="saveScrollPosDatosCargas();" class="col-10 tablaFija" style="overflow-y: scroll; height: 170px">
                    <asp:GridView ID="grdListaCargas" AutoGenerateColumns="false" CssClass="table" OnRowCommand="grdListaCargas_RowCommand"
                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                        Width="100%" runat="server" EmptyDataText="No se ha encontrado ninguna registro de la carga seleccionada...">
                        <Columns>
                            <asp:TemplateField HeaderText="# Carga">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroCargaGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_CARGA") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Sucursal">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSucursalGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL_CARGA") %>'></asp:Label>
                                    <asp:Label ID="lblNombreSucursalGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_SUCURSAL") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Usuario">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoUsuarioGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO_CARGA") %>'></asp:Label>
                                    <asp:Label ID="lblNombreUsuarioGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRES_USUARIO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Institución">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoInstitucionGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_INSTITUCION") %>'></asp:Label>
                                    <asp:Label ID="lblNombreInstitucionGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_INSTITUCION") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Persona">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoPersonaGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PERSONA") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Nombre">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombrePersonaGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRES") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ID">
                                <ItemTemplate>
                                    <asp:Label ID="lblIdPersonAGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_IDENTIFICACION") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Concepto">
                                <ItemTemplate>
                                    <asp:Label ID="lblConceptoAGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CONCEPTO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="F.Ini.Vigen.">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaIniciaLVigenciaGRDCARGALISTA" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_VIGENCIA_INI")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="F.Fin.Vigen.">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaFinalVigenciaGRDCARGALISTA" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"FECHA_VIGENCIA_FIN")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="VALOR">
                                <ItemTemplate>
                                    <asp:Label ID="lblValorGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_TOTAL") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <asp:Label ID="lblEstadoGRDCARGALISTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:ButtonField CommandName="eliminar_registro" Text="Eliminar" ItemStyle-ForeColor="#cc3300"></asp:ButtonField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <div class="col-10" style="display: none">
                <asp:Label ID="lblNumeroRegistro" runat="server" Text="0"></asp:Label>
                <asp:Label ID="lblCodigoInstitucion" runat="server"></asp:Label>
                <asp:Label ID="lblNumeroCarga" runat="server"></asp:Label>

                <asp:Label ID="lblNumLineaReg" runat="server"></asp:Label>
                <asp:Label ID="lblNumeroCargaReg" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoInstReg" runat="server"></asp:Label>
                <asp:Label ID="lblCodigoPersonaReg" runat="server"></asp:Label>
                <asp:Label ID="lblNumeroIdenReg" runat="server"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnCargarArchivo" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
