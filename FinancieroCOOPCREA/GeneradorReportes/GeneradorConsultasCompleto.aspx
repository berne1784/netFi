<%@ Page Title="Generador Reportes" Language="C#" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="GeneradorConsultasCompleto.aspx.cs" Inherits="_Default" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="../jquery/jquery.min.js"></script>
    <script languaje="javascript" type="text/javascript">
        function CancelarG() {
            document.getElementById('<%=ddlReportes.ClientID %>').value = "1";
            __doPostBack("<%= ddlReportes.UniqueID %>", "");
        }

        function Cancelar1() {
        }

        function Cancelar2() {
        }

        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function cancelB() {
            window.parent.document.getElementById('btnCancelpnlBuscar').click();
            __doPostBack("<%= btnSalirIngreClave.UniqueID %>", "");
        }


    </script>

    <style type="text/css">
        .tablaOculta tr td, .tablaOculta tr th {
            display: none;
        }

        .tablaOculta tr .mostrarTabla {
            display: table-cell !important;
        }

        .sizeMod a {
            font-size: 13px;
        }

        .hiddenColumn {
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server">
    </asp:ScriptManager>

    <script>
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCredLiq();
            setScrollPosGrupos();
            setScrollPosUsuarios();
        }

        function pageLoad() {
            function EndRequestHandler(sender, args) {
                setScrollPosCredLiq();
                setScrollPosGrupos();
                setScrollPosUsuarios();
            }
        }

        //---//
        function saveScrollPosCredLiq() {
            try {
                document.getElementById("<%=scrollPosCredLiq.ClientID%>").value = document.getElementById("divScrollPosCredLiq").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCredLiq() {
            try {
                document.getElementById("divScrollPosCredLiq").scrollTop =
                    document.getElementById("<%=scrollPosCredLiq.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //---//
        function saveScrollPosGrupos() {
            try {
                document.getElementById("<%=scrollPosGrupos.ClientID%>").value = document.getElementById("divScrollPosGrupos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosGrupos() {
            try {
                document.getElementById("divScrollPosGrupos").scrollTop =
                    document.getElementById("<%=scrollPosGrupos.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //---//
        function saveScrollPosUsuarios() {
            try {
                document.getElementById("<%=scrollPosUsuarios.ClientID%>").value = document.getElementById("divScrollPosUsuarios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuarios() {
            try {
                document.getElementById("divScrollPosUsuarios").scrollTop =
                    document.getElementById("<%=scrollPosUsuarios.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>

    <input type="hidden" id="scrollPosCredLiq" name="scrollPosCredLiq" value="0" runat="server" />
    <input type="hidden" id="scrollPosGrupos" name="scrollPosGrupos" value="0" runat="server" />
    <input type="hidden" id="scrollPosUsuarios" name="scrollPosUsuarios" value="0" runat="server" />

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-wrap">

                <div class="col-8 flex flex-wrap">
                    <div class="col-5">

                        <!--GRUPO DE REPORTES-->
                        <div class="col-10 caja">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label7" runat="server" Text="Grupo de Reportes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="0" Height="150px" CssClass="tabs flex flex-wrap col-10">
                                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="TabPanel1">
                                    <HeaderTemplate>REPORTES</HeaderTemplate>
                                    <ContentTemplate>
                                        <div id="divScrollPosCredLiq" onscroll="saveScrollPosCredLiq();" class="tablaFija scroll-y" style="max-height: 135px;">
                                            <asp:GridView ID="grdGrupos" runat="server" AutoGenerateColumns="False"
                                                Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                CssClass="table" OnSelectedIndexChanged="grdGrupos_SelectedIndexChanged" OnRowCommand="grdGrupos_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="CODIGO_GRUPO" HeaderText="CODIGO">
                                                        <HeaderStyle HorizontalAlign="Justify" Height="10px" Width="25px" />

                                                        <ItemStyle HorizontalAlign="Justify" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="NOMBRE_GRUPO" HeaderText="NOMBRES">
                                                        <HeaderStyle HorizontalAlign="Justify" />

                                                        <ItemStyle HorizontalAlign="Justify" />
                                                    </asp:BoundField>
                                                    <asp:CommandField ShowSelectButton="True">

                                                        <ItemStyle ForeColor="#000099" CssClass="sizeMod" />
                                                    </asp:CommandField>

                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle ForeColor="Red" CssClass="sizeMod" />
                                                    </asp:ButtonField>
                                                </Columns>
                                                <SelectedRowStyle BackColor="Yellow" />
                                            </asp:GridView>

                                        </div>
                                    </ContentTemplate>

                                </asp:TabPanel>

                                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="TabPanel1">
                                    <HeaderTemplate>INGRESO MODIFICACIÓN</HeaderTemplate>
                                    <ContentTemplate>
                                        <div class="col-10 flex flex-just-center">
                                            <div class="col-6 caja">
                                                <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label1" runat="server" Text="Codigo:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtCodGrupo" runat="server" CssClass="col-3"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="txtCodGrupo_FilteredTextBoxExtender" FilterType="Numbers"
                                                            runat="server" TargetControlID="txtCodGrupo">
                                                        </asp:FilteredTextBoxExtender>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-2">
                                                        <asp:Label ID="Label2" runat="server" Text="Nombre:"></asp:Label>
                                                    </div>
                                                    <div class="col-8">
                                                        <asp:TextBox ID="txtNomGrupo" runat="server" CssClass="col-10"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-5 caja">
                                                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                                                    </div>
                                                    <div class="col-5 caja">
                                                        <asp:Button ID="btnGrabar" runat="server" Text="Grabar" OnClick="btnGrabar_Click" CssClass="col-10" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <asp:Panel ID="Panel3" runat="server" CssClass="PanelEst" Width="478px">
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:TabPanel>
                            </asp:TabContainer>
                        </div>
                    </div>

                    <div class="col-5">

                        <!--LISTA DE REPORTES-->
                        <div class="col-10 caja">
                            <div class="col-10 txt-align-left">
                                <asp:Label ID="Label8" runat="server" Text="Lista de Reportes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div id="divScrollPosGrupos" onscroll="saveScrollPosGrupos();" style="height: 186px;" class="tablaFija scroll-y">
                                <asp:GridView ID="grdReportes" runat="server" AutoGenerateColumns="False"
                                    Width="100%" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    OnSelectedIndexChanged="grdReportes_SelectedIndexChanged" EmptyDataText="El Grupo Seleccionado no Contiene Reportes..." OnRowCommand="grdReportes_RowCommand">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCodigoGrupo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_grupo")%> '
                                                    Visible="False"></asp:TextBox>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="orden" HeaderText="ORDEN">
                                            <HeaderStyle HorizontalAlign="Justify" />
                                            <ItemStyle HorizontalAlign="Justify" />
                                        </asp:BoundField>

                                        <asp:BoundField DataField="nombre_reporte" HeaderText="NOMBRE REPORTE">
                                            <HeaderStyle HorizontalAlign="Justify" />
                                            <ItemStyle HorizontalAlign="Justify" />
                                        </asp:BoundField>

                                        <asp:BoundField DataField="consulta_sql" HeaderText="CONSULTA" Visible="false">
                                            <HeaderStyle HorizontalAlign="Justify" />
                                            <ItemStyle HorizontalAlign="Justify" />
                                        </asp:BoundField>

                                        <asp:BoundField DataField="titulo_reporte" HeaderText="TITULO" Visible="false">
                                            <HeaderStyle HorizontalAlign="Justify" />
                                            <ItemStyle HorizontalAlign="Justify" />
                                        </asp:BoundField>

                                        <asp:BoundField DataField="alterna" HeaderText="EJECUTA API" ItemStyle-CssClass="hiddenColumn" HeaderStyle-CssClass="hiddenColumn" />

                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True">

                                            <ItemStyle ForeColor="#000099" CssClass="sizeMod" />
                                        </asp:CommandField>

                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">

                                            <ItemStyle ForeColor="Red" CssClass="sizeMod" />

                                        </asp:ButtonField>

                                    </Columns>
                                    <SelectedRowStyle BackColor="Yellow" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                    <!--DATOS GUARDAR REPORTES-->
                    <div class="col-10 caja flex flex-wrap">
                        <div class="col-2 flex flex-align-items-center flex-just-s-between">
                            <div class="col-5">
                                <asp:Label ID="Label3" runat="server" Text="Orden: "></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:TextBox ID="txtOrden" runat="server" CssClass="col-10"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtOrden_FilteredTextBoxExtender" FilterType="Numbers"
                                    runat="server" TargetControlID="txtOrden">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>
                        <div class="col-6">
                            <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                                <div class="col-2">
                                    <asp:Label ID="Label4" runat="server" Text="Nombre Consulta: "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtNomConsulta" runat="server" CssClass="col-10"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                                <div class="col-2">
                                    <asp:Label ID="Label5" runat="server" Text="Titulo Consulta: "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtTituloConsulta" runat="server" CssClass="col-10"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-2 flex flex-align-items-center">
                            <asp:Button ID="btnGrabar1" runat="server" Text="GRABAR" OnClick="btnGrabar1_Click" CssClass="col-10" />
                        </div>
                    </div>

                    <!--DISENAR REPORTE-->
                    <div class="col-10 caja flex flex-wrap">
                        <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="1" Height="210px"
                            Width="100%" CssClass="tabs flex flex-wrap col-10">
                            <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="TabPanel1">
                                <HeaderTemplate>DISEÑAR REPORTE</HeaderTemplate>
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-3">
                                            <div id="divScrollPosUsuarios" onscroll="saveScrollPosUsuarios();" style="height: 200px;" class="tablaFija scroll-y">
                                                <asp:GridView ID="grdVariables" runat="server" AutoGenerateColumns="False" CssClass="table" OnSelectedIndexChanged="grdVariables_SelectedIndexChanged" Width="100%"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtCodVar" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo")%> ' Visible="false"></asp:TextBox>
                                                                <asp:TextBox ID="txtVariable" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "variable")%> ' Visible="false"></asp:TextBox>
                                                                <asp:TextBox ID="txtVarEtiqueta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "etiqueta")%> ' Visible="false"></asp:TextBox>
                                                                <asp:TextBox ID="txtVarTipoVar" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "tipo_variable")%> ' Visible="false"></asp:TextBox>
                                                                <asp:TextBox ID="txtVarConsulta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "consulta")%> ' Visible="false"></asp:TextBox>
                                                            </ItemTemplate>
                                                            <HeaderStyle Height="10px" HorizontalAlign="Justify" Width="1px" />
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="variable" HeaderText="VARIABLE">
                                                            <HeaderStyle Height="10px" HorizontalAlign="Justify" Width="25px" />
                                                            <ItemStyle HorizontalAlign="Justify" />
                                                        </asp:BoundField>
                                                        <asp:CommandField ShowSelectButton="True">
                                                            <ItemStyle ForeColor="#000099" CssClass="sizeMod" />
                                                        </asp:CommandField>
                                                    </Columns>
                                                    <SelectedRowStyle BackColor="Yellow" />
                                                </asp:GridView>
                                            </div>
                                        </div>
                                        <div class="col-7">

                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-2">
                                                    <asp:Label ID="Label10" runat="server" Text="SQL"></asp:Label>
                                                </div>
                                                <div class="col-2">
                                                    <asp:Button ID="btnProbar" runat="server" CssClass="botonesFormularios" Height="25px" OnClick="btnProbar_Click" Text="Ejecutar" Width="140px" />
                                                </div>
                                                <div class="col-10">
                                                    <asp:TextBox ID="txtConsulta" runat="server" Height="167px" TextMode="MultiLine" Width="859px"></asp:TextBox>
                                                    <asp:TextBox ID="txtConsulta1" runat="server" Visible="False"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>
                            <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="TabPanel1">
                                <HeaderTemplate>EJECUCIÓN REPORTE</HeaderTemplate>
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-3">
                                            <asp:Panel ID="pnlAgregarControles" ScrollBars="Vertical" runat="server" CssClass="col-10" Height="178px">
                                            </asp:Panel>
                                        </div>
                                        <div class="col-7">
                                            <asp:TextBox ID="txtConEjecuRepor" runat="server" Height="167px" ReadOnly="True" TextMode="MultiLine" CssClass="col-10"></asp:TextBox>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>
                        </asp:TabContainer>
                    </div>
                </div>

                <!--BOTONES DE CONTROL-->
                <div class="col-2">
                    <div class="col-10 caja txt-align-center">
                        <asp:Label ID="Label9" runat="server" Text="Reportes XML" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        <br />
                        <asp:DropDownList ID="ddlReportes" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlReportes_SelectedIndexChanged" ToolTip="Reportes" CssClass="col-10">
                        </asp:DropDownList>
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnPermisosUsuarios" runat="server" CssClass="col-10" OnClick="btnPermisosUsuarios_Click" Text="Permisos Usuarios" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnVariables" runat="server" CssClass="col-10" OnClick="btnVariables_Click" Text="Variables" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnRepEspeciales" runat="server" CssClass="col-10" OnClick="btnRepEspeciales_Click" Text="Reportes Especiales" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnReporContables" runat="server" OnClick="btnReporContables_Click" Text="Reportes Contables" CssClass="col-10" />
                    </div>

                    <asp:Panel ID="pnlBotonesExportar" runat="server">

                        <div class="col-10 caja">
                            <asp:Label ID="Label6" runat="server" Text="Separador para <br> Archivo de Texto : "></asp:Label>
                            <asp:TextBox ID="txtSeparador" runat="server" Width="50px">|</asp:TextBox>
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnExportarExcel" runat="server" CssClass="col-10" OnClick="btnExportarExcel_Click" Text="Exportar Archivo Excel" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnExportarArchivo" runat="server" CssClass="col-10" OnClick="btnExportarArchivo_Click" Text="Exportar Archivo Texto" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnArchivoXML" runat="server" CssClass="col-10" OnClick="btnArchivoXML_Click" Text="Exportar Archivo XML" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnArchivoPDF" runat="server" CssClass="col-10" OnClick="btnArchivoPDF_Click" Text="Exportar Archivo PDF" />
                        </div>

                        <div>
                            <asp:Label ID="lblEtiqueta" runat="server"></asp:Label>
                            <asp:Label ID="lblDato" runat="server"></asp:Label>
                            <asp:Label ID="lblRuta" runat="server"></asp:Label>
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <div class="col-10" style="display: none">
                <asp:Label ID="lblCodigo" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodOrden" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodGrupo" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblDireccion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblEjecutaApi" runat="server" Visible="False"></asp:Label>
            </div>

            <asp:LinkButton ID="LinkButton5" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelG" Drag="true" OkControlID="btnOkayG" OnCancelScript="CancelarG();"
                OnOkScript="NewExpanseOkayG();" PopupControlID="PanelG" TargetControlID="LinkButton5">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayG" value="Done" type="button" />
                <input id="btnCancelG" value="Cancel" type="button" />
            </div>

            <div id="PanelG" style="display: none;">
                <iframe id="Iframe5" runat="server" frameborder="0" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton2" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                CancelControlID="btnCancel2" Drag="true" OkControlID="btnOkay2" OnCancelScript="Cancelar2();"
                OnOkScript="NewExpanseOkay2();" PopupControlID="Panel222" TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay2" value="Done" type="button" />
                <input id="btnCancel2" value="Cancel" type="button" />
            </div>

            <div id="Panel222" style="display: none;">
                <iframe id="Iframe2" runat="server" frameborder="0" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar" CancelControlID="btnCancelpnlBuscar"
                PopupControlID="pnlCargaBusqueda" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-4">
                    <div class="modal-header" id="Div3" style="text-align: center">
                        <div class="TitlebarLeft" style="text-align: center">
                            <h2>Ingrese la Clave</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelB();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">
                            <asp:TextBox ID="txtClaveElimina" runat="server" TextMode="Password" CssClass="col-10 txt-align-center"></asp:TextBox>
                        </div>
                        <div class="col-10 txt-align-center" style="margin-top: 5px">
                            <asp:Label ID="lblMensajeError" runat="server"></asp:Label>
                        </div>
                        <div class="col-10" style="margin-top: 5px">
                            <div>
                                <asp:Button ID="btnEliminarRegistros" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminarRegistros_Click" />
                            </div>
                            <div>
                                <asp:Button ID="btnEliminarGrupos" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminarGrupos_Click" />
                            </div>
                            <div style="display: none">
                                <asp:Button ID="btnSalirIngreClave" runat="server" Text="Salir" CssClass="botonesFormularios" Height="35px" OnClick="btnSalirIngreClave_Click" Width="100px" />
                                <input id="btnOkpnlBuscar" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                                <input id="btnCancelpnlBuscar" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnArchivoPDF" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

