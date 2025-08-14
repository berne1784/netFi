<%@ Page Language="C#" Title="Devolución de Bienes" AutoEventWireup="true" EnableEventValidation="false" MasterPageFile="~/principal.master" CodeFile="DevolucionBienes.aspx.cs" Inherits="ActivosFijos_DevolucionBienes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkm()
        { }

        function Cancelarm()
        { }

        /*function NewExpanseOkayi()
        { __doPostBack("<= Buttoni.UniqueID %>", ""); }*/

        function NewExpanseOkayi() {
            document.getElementById('<%=txtNumDocBusqueda.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }

        function Cancelari() {
            /*document.getElementById('<=txtCodigoSocio.ClientID %>').value = "";*/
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
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosBienesDev();
        }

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
    </script>
    <input type="hidden" id="scrollPosBienesDev" name="scrollPosBienesDev" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="DEVOLUCIÓN DE BIENES" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                        <input id="Hiddeni" type="hidden" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnGrabar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGrabar_Click" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnDescargarPDF" runat="server" Text="PDF" CssClass="col-10" OnClick="btnDescargarPDF_Click" />
                    </div>
                </div>

                <div class="col-5 flex flex-wrap">
                    <div class="col-5 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label14" runat="server" Text="Usuario Origen" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label11" runat="server" Text="Usuario: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCodUsuario" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                <asp:DropDownList ID="ddlUsuarios" runat="server" CssClass="col-7" OnSelectedIndexChanged="ddlUsuarios_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label13" runat="server" Text="Departamento: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCodDep" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                <asp:DropDownList ID="ddlDepartamento" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlDepartamento_SelectedIndexChanged" CssClass="col-7" Enabled="False"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label12" runat="server" Text="Sucursal: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCodSucursal" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                <asp:DropDownList ID="ddlSucursales" runat="server" CssClass="col-7" Enabled="false" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                            </div>
                        </div>
                    </div>

                    <div class="col-5 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label15" runat="server" Text="Usuario Destino" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label10" runat="server" Text="# Solicitud: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:Label ID="lblNumeroSolicitud" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                <asp:TextBox ID="TextBox1" runat="server" AutoPostBack="true" Style="display: none"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label2" runat="server" Text="# Documento: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:Label ID="lblNumDocumento" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                <asp:TextBox ID="txtNumDocBusqueda" runat="server" AutoPostBack="true" Style="display: none"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label3" runat="server" Text="Fecha: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtFecha" runat="server" Enabled="False" CssClass="col-4"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label4" runat="server" Text="Usuario: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCodUsuarioBodeguero" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                <asp:DropDownList ID="ddlUsuariosBodeguero" runat="server" CssClass="col-7" OnSelectedIndexChanged="ddlUsuariosBodeguero_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                            <div class="col-3">
                                <asp:Label ID="Label7" runat="server" Text="Departamento: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCodDepBodeguero" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                <asp:DropDownList ID="ddlDepartamentoBodeguero" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlDepartamentoBodeguero_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label5" runat="server" Text="Sucursal:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCodSucursalBodeguero" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                <asp:DropDownList ID="ddlSucursalesBodeguero" runat="server" Enabled="true" CssClass="col-7" OnSelectedIndexChanged="ddlSucursalesBodeguero_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label6" runat="server" Text="Observaciones: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtObservaciones" runat="server" Height="60px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>
                    </div>


                    <div class="col-10 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                            <asp:Label ID="Label16" runat="server" Text="Bienes para la Devolución" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                            <div class="col-6 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-4">
                                    <asp:RadioButtonList ID="rblActivosBienesControl" AutoPostBack="true" OnSelectedIndexChanged="rblActivosBienesControl_SelectedIndexChanged" CssClass="txt-small" runat="server">
                                        <asp:ListItem Selected="True" Value="A">Activos</asp:ListItem>
                                        <asp:ListItem Value="B">Bienes de Control</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-4">
                                    <asp:Label ID="Label9" runat="server" Text="Código Bien"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtCodigoBien" CssClass="col-10" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-2">
                                    <br />
                                    <asp:Button ID="btnBuscarBienCodigo" runat="server" Text="Buscar" OnClick="btnBuscarBienCodigo_Click" />
                                </div>
                            </div>
                            <div class="col-4 flex flex-just-end">
                                <asp:CheckBox ID="chkSeleccionarTodo" runat="server" Text="Seleccionar todo: " CssClass="txt-small" Style="margin-right: 25px" TextAlign="Left" AutoPostBack="true" OnCheckedChanged="chkSeleccionarTodo_CheckedChanged" />
                            </div>
                        </div>

                        <div id="divBienesDev" onscroll="saveScrollPosBienesDev();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdBieneDevolucion" runat="server" CssClass="table" Width="100%"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" EmptyDataText="No existe registro de Bienes para la Devolución...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBienDescripGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBienCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Serie">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSerieGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_SERIE")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBienValorGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VALOR")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID Doc.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBienIdDocgrdGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CI_DOCUMENTO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="# Solicitud" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroSolcitudgrdGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SOLICITUD")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIdgrdGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" Visible="false" HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtObsGRD" runat="server" Enabled="false"></asp:TextBox>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>

                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                        <asp:Label ID="Label8" runat="server" Text="Bienes Devueltos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel2" runat="server" Height="415px" ScrollBars="Vertical">
                            <asp:GridView ID="grdBienes" runat="server" CssClass="table" AutoGenerateColumns="False" Width="100%" OnRowCommand="grdBienes_RowCommand" 
                                 HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay Datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código del Bien">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodBienGRDUSBIEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción del Bien">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDecipBienGRDUSBIEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorGRDBIEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AB_VALOR")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID Doc." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDocGRDBIEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CI_DOCUMENTO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <%--<asp:TemplateField HeaderText="Serie">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBienGRDSerie" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Pv_ab_serie")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>

                                    <asp:TemplateField HeaderText="Observaciones" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObsGRDBIEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AB_OBSERVACIONES")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="foto" Text="Subir Foto" />
                                </Columns>
                            </asp:GridView>

                            <asp:GridView ID="grdActivosBienesTemp" runat="server" CssClass="table" AutoGenerateColumns="False" Width="100%" OnRowCommand="grdBienes_RowCommand" 
                                 HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No hay Datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código del Bien">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodBienGRDACTBIE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción del Bien">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDecipBienGRDACTBIE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorGRDACTBIE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AB_VALOR")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID Doc.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDocGRDACTBIE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CI_DOCUMENTO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObsGRDACTBIE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AB_OBSERVACIONES")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Solicitud" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroSolcitudgrdGRDACTBIE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SOLICITUD")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIdgrdGRDACTBIE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            </div>

            <!--CARGA LA DOCUMENTOLOGIA-->
            <asp:LinkButton ID="LinkButtonDOCUFIN" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUFIN" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUFIN" Drag="true"
                OkControlID="btnOkayDOCUFIN" PopupControlID="PanelDOCUFIN"
                TargetControlID="LinkButtonDOCUFIN">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUFIN" value="Done" type="button" />
                <input id="btnCancelDOCUFIN" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUFIN" type="hidden" />
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnDescargarPDF" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
