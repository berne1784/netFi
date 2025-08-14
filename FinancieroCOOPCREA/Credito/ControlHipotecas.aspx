<%@ Page Language="C#" Title="Control de Hipotecas" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ControlHipotecas.aspx.cs" Inherits="Credito_ControlHipotecas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayLG(vari) {
            if (vari == 'SI') {
                document.getElementById('<%=txtCodSocioIncial.ClientID %>').value = document.getElementById('hidCodI').value;
                document.getElementById('<%=txtNomSocioIncial.ClientID %>').value = document.getElementById('hidNomI').value;
            }

            if (vari == 'SF') {
                document.getElementById('<%=txtCodSocioFinal.ClientID %>').value = document.getElementById('hidCodF').value;
                document.getElementById('<%=txtNomSocioFinal.ClientID %>').value = document.getElementById('hidNomF').value;
            }
        }
        function CancelarLG() {
        }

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
            setScrollPos();
        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
               document.getElementById("<%=scrollPos.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Control de Garantias Reales" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <asp:RadioButtonList ID="rblTpoConsulta" runat="server" RepeatDirection="Vertical" CssClass="col-10 txt-small" OnSelectedIndexChanged="rblTpoConsulta_SelectedIndexChanged" AutoPostBack="True">
                        <asp:ListItem Value="F" Selected="True">Consulta por Fecha</asp:ListItem>
                        <asp:ListItem Value="S">Consulta por Socio</asp:ListItem>
                        <asp:ListItem Value="N">Consulta por Número de Crédito</asp:ListItem>
                        <asp:ListItem Value="D">Consulta por Dueño del Bien</asp:ListItem>

                    </asp:RadioButtonList>
                </div>
                <div class="col-2 caja">
                    <asp:Panel ID="pnlFecha" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-3">
                                <asp:Label ID="Label2" runat="server" Text="Fecha Final: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="col-6" Font-Bold="True"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaInicial">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image1" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                <asp:MaskedEditExtender ID="txtFechaInicial_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial">
                                </asp:MaskedEditExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label3" runat="server" Text="Fecha Final: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="True"></asp:TextBox>
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaFinal">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image2" runat="server" Height="20px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="20px" />
                                <asp:MaskedEditExtender ID="txtFechaFinal_MaskedEditExtender" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal">
                                </asp:MaskedEditExtender>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
                <div class="col-4 caja">
                    <asp:Panel ID="pnlSocios" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-3">
                                <asp:Label ID="Label4" runat="server" Text="Socio Inicial: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCodSocioIncial" runat="server" CssClass="col-2"></asp:TextBox>
                                <asp:TextBox ID="txtNomSocioIncial" runat="server" CssClass="col-6" Enabled="False"></asp:TextBox>
                                <asp:Button ID="btnBuscaSocioInicial" runat="server" Text="..." OnClick="btnBuscaSocioInicial_Click" />
                                <input id="hidCodI" type="hidden" />
                                <input id="hidNomI" type="hidden" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label5" runat="server" Text="Socio Final: "></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCodSocioFinal" runat="server" CssClass="col-2"></asp:TextBox>
                                <asp:TextBox ID="txtNomSocioFinal" runat="server" CssClass="col-6" Enabled="False"></asp:TextBox>
                                <asp:Button ID="btnBuscaSocioFinal" runat="server" Text="..." OnClick="btnBuscaSocioFinal_Click" />
                                <input id="hidCodF" type="hidden" />
                                <input id="hidNomF" type="hidden" />
                            </div>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlNumeroCredito" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-3">
                                <asp:Label ID="Label7" runat="server" Text="Número de Crédito:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtNumeroCredito" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlDuenoBien" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-3">
                                <asp:Label ID="Label8" runat="server" Text="Apellidos Dueño:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtApellidos" style="text-transform:uppercase" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                            <div class="col-3">
                                <asp:Label ID="Label9" runat="server" Text="Nombres Dueño:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtNombres" style="text-transform:uppercase" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
                <div class="col-2 caja">
                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="Label6" runat="server" Text="Estados" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <asp:DropDownList ID="ddlConulta" CssClass="col-10" runat="server"></asp:DropDownList>
                    </div>

                    <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-5 caja">
                            <asp:Button ID="btnProcesar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" Text="Buscar" CssClass="col-10 bg-high-blue" OnClick="btnProcesar_Click" />
                        </div>
                        <div class="col-5 caja">
                            <asp:Button ID="btnGuardar" runat="server" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" Text="Guardar" CssClass="col-10 bg-high-blue" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-10 caja">
                <div class="col-10 flex flex-wrap">
                    <div class="col-2">
                        <asp:CheckBox ID="chkSeleccionarTodos" Text="Seleccinar Todos: " CssClass="txt-small" TextAlign="Left" AutoPostBack="true" OnCheckedChanged="chkSeleccionarTodos_CheckedChanged" runat="server" />
                    </div>
                    
                    <div class="col-3">
                        <asp:Label ID="Label10" runat="server" Text="Cambiar a: "></asp:Label>
                        <asp:DropDownList ID="ddlEstadoDetalle" AutoPostBack="true" OnSelectedIndexChanged="ddlEstadoDetalle_SelectedIndexChanged" runat="server"></asp:DropDownList>
                    </div>
                </div>

                <div class="col-10" style="margin-top:5px">
                    <div id="divScroll" class="tablaFija col-10" onscroll="saveScrollPos();" style="height: 300px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                        <asp:GridView ID="grdHipotecas" runat="server" Width="100%" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" OnRowCommand="grdHipotecas_RowCommand" EmptyDataText="No Existe Registro de Hipotecas para el tipo de busqueda Seleccionado.." OnRowDataBound="grdHipotecas_RowDataBound">
                            <Columns>
                                <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ESTADOS">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlEstadosGRDHIPO" Enabled="false" AppendDataBoundItems="true" runat="server" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Est." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoEstadoGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_estado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="#Credito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCreditoGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_credito") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Credito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaCreditoGRDHIPO" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fecha_credito")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cantidad Soli.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCantidadSolicitadaGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cant_soli") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nom.Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descrip.Bien">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionBienGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion_bien") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Avaluo" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAvaluoGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"avaluo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Hipo.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaHipotecaGRDHIPO" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"Fecha_hipoteca")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Apellidos Propie.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblApellidosPropietarioGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"apellidos_propietario") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombres Propie.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombresPropietarioGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombres_propietario") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# ID Propie.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumIdPropieGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"num_id_propietario") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="#Formaliza." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumFormalizacionGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"num_formaliza") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="#Archi." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroArchivoGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_archivo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                OkControlID="btnOkay" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
