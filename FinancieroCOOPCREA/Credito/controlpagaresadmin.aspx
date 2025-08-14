<%@ Page Title="Control de Pagaré" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="controlpagaresadmin.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="../jquery/jquery.min.js"></script>
    <script type="text/javascript">

        function NewExpanseOkayBR() {
            document.getElementById('<%=txtNumeroActa.ClientID %>').value = window.parent.document.getElementById('HiddenBR').value;
            document.getElementById('<%=txtEntSali.ClientID %>').value = window.parent.document.getElementById('HiddenES').value;

            __doPostBack("<%= txtNumeroActa.UniqueID %>", "");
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

        function cancelPC() {
            window.parent.document.getElementById('btnCancelPRECANCRED').click();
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
            setScrollPosDatos();
            setScrollPosDetalle();
        }

        function saveScrollPosDatos() {
            try {
                document.getElementById("<%=scrollPosDatos.ClientID%>").value = document.getElementById("divScrollDatos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDatos() {
            try {
                document.getElementById("divScrollDatos").scrollTop = document.getElementById("<%=scrollPosDatos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************************

        //*******************
        function saveScrollPosDetalle() {
            try {
                document.getElementById("<%=scrollPosDetalle.ClientID%>").value = document.getElementById("divScrollDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalle() {
            try {
                document.getElementById("divScrollDetalle").scrollTop = document.getElementById("<%=scrollPosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosDatos" name="scrollPosDatos" value="0" runat="server" />
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox3" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Control de Pagaré" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10">
                <asp:Label ID="lblPerfil" runat="server" ForeColor="#ff0066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                <asp:Label ID="lblacta_env_jef" runat="server" ForeColor="#ff0066" Font-Bold="true" CssClass="txt-medium" Visible="false"></asp:Label>
                <br>
                <asp:Label ID="Label16" runat="server" Text="Nro Acta Recepción:" Visible="false"></asp:Label>
                <asp:Label ID="lblNumeroActaRecepcion" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-7 caja">

                    <div class="col-10 ">
                        <asp:LinkButton ID="lnkAgregarTodos" runat="server" OnClick="lnkAgregarTodos_Click">Agregar Selección</asp:LinkButton>

                    </div>

                    <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-end">
                        <div class="col-3">
                            <asp:Label ID="Label17" runat="server" Text="Nro Registro:" Visible="true"></asp:Label>
                            <asp:Label ID="lblnroregistros" runat="server" Text="" Visible="true"></asp:Label>
                        </div>
                        <div class="col-7 flex flex-align-content-center flex-align-items-center flex-just-end">
                            <asp:Label ID="lblSeleccionaTodo" Visible="false" runat="server"></asp:Label>
                            <asp:Label ID="lblEstadoParaImp" Visible="false" runat="server"></asp:Label>

                            <asp:CheckBox ID="chkSeleccionaTodos" CssClass="txt-small" Style="margin-right: 30px" OnCheckedChanged="chkSeleccionaTodos_CheckedChanged" AutoPostBack="true" Text="Seleccionar Todo " TextAlign="Left" runat="server" />
                        </div>
                    </div>

                    <div id="divScrollDatos" onscroll="saveScrollPosDatos();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdDatos" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                            EmptyDataText="No se ha encontrado ningun registro...." Width="100%" OnRowCommand="grdDatos_RowCommand">
                            <Columns>

                                <asp:ButtonField CommandName="agregar" Text="Agregar" Visible="false" />

                                <asp:TemplateField HeaderText="Seleccion">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSeleccion" runat="server" Text="" AutoPostBack="True" Checked="true" OnCheckedChanged="chkSeleccion_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtObservacionesGRD" Text='<%# Eval("observaciones") %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Num. Credito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumCredito" Text='<%# Eval("numero_credito") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Codigo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocio" Text='<%# Eval("codigo_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombres">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRD" Text='<%# Eval("nombre_socio") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Entrega">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaEntregaGRD" Text='<%# Convert.ToDateTime( Eval("fecha_credito")).ToShortDateString() %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValroGRD" Text='<%# Eval("cant_soli") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Valor Pendiente">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorPendienteGRD" Text='<%# Eval("saldo_capital") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGRD" Text='<%# Eval("descripcion_estado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Codigo Estado" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoEstadoGRD" Text='<%# Eval("codigo_estado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tiene Hipoteca" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTieneHipotecaGRD" Text='<%# Eval("tiene_hipoteca") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Acta" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNroActaGRD" Text='<%# Eval("num_acta") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sucursal" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSucursalGRD" Text='<%# Eval("codigo_sucursal") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Estado Docum." >
                                    <ItemTemplate>
                                        <asp:Label ID="lblAceptadoGRD" Text='<%# Eval("est_documento") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:BoundField DataField="est_documento" HeaderText="Estado Docum." />--%>
                                <asp:TemplateField HeaderText="Reprog." Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblReprogramadoGRD" Text='<%# Eval("reprogramado") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Label ID="Label8" runat="server" Text="Información de créditos agregados para generar acta" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label13" runat="server" Text="Nro Acta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblNumeroActa" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:TextBox ID="txtNumeroActa" Style="display: none" AutoPostBack="true" OnTextChanged="txtNumeroActa_TextChanged" runat="server"></asp:TextBox>
                            <asp:TextBox ID="txtEntSali" runat="server" Style="display: none"></asp:TextBox>
                            <input id="HiddenBR" type="hidden" />
                            <input id="HiddenES" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 10px">
                        <div id="divScrollDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdDetalle" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                                EmptyDataText="No se ha encontrado ningun registro...." Width="100%" OnRowCommand="grdDetalle_RowCommand">
                                <Columns>
                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#cc0000" />

                                    <asp:TemplateField HeaderText="Num. Credito">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCreditoGRDDET" Text='<%# Eval("numero_credito") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Codigo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSocioGRDDET" Text='<%# Eval("codigo_socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombres">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreSocioGRDDET" Text='<%# Eval("nombre_socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Entrega">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaEntregaGRDDET" Text='<%# Convert.ToDateTime(Eval("fecha_credito")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValroGRDDET" Text='<%# Eval("cant_soli") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor Pendiente">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorPendienteGRDDET" Text='<%# Eval("saldo_capital") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservaconesGRDDET" Text='<%# Eval("observaciones") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Codigo Estado" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoEstadoGRDDET" Text='<%# Eval("codigo_estado") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Num.Acta.Anterior" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumActaAnteriorGRDDET" Text='<%# Eval("num_acta_anterior") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sucur." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodSucursalGRDDET" Text='<%# Eval("codigo_sucursal") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Reprog." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReprogramadoGRDDET" Text='<%# Eval("reprogramado") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-3 caja">
                    <div class="col-10 flex caja flex-just-center" style="margin-top: 5px">
                        <div class="col-2  flex flex-just-center">
                            <asp:RadioButton ID="optConsulta" runat="server" AutoPostBack="True" CssClass="txt-small" Checked="True" GroupName="a" OnCheckedChanged="optConsulta_CheckedChanged" Text="Consulta" />
                        </div>
                        <div class="col-2 flex flex-just-center">
                            <asp:RadioButton ID="optGenerar" runat="server" AutoPostBack="True" CssClass="txt-small" GroupName="a" OnCheckedChanged="optGenerar_CheckedChanged" Text="Generar" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-4">
                            <asp:Label ID="Label2" runat="server" Text="Fecha Inicial Crédito:"></asp:Label>
                        </div>
                        <div class="col-6">
                            <asp:TextBox ID="txtFechaI" CssClass="col-4" runat="server"></asp:TextBox>
                            <asp:CalendarExtender
                                ID="txtFechaI_CalendarExtender" runat="server" Enabled="true" Format="dd/MM/yyyy"
                                PopupButtonID="Image3" TargetControlID="txtFechaI">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-4">
                            <asp:Label ID="Label3" runat="server" Text="Fecha Final Crédito:"></asp:Label>
                        </div>
                        <div class="col-6">
                            <asp:TextBox ID="txtFechaF" CssClass="col-4" runat="server"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaF_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy"
                                PopupButtonID="Image4" TargetControlID="txtFechaF">
                            </asp:CalendarExtender>
                            <asp:Image ID="Image4" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-7">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-6">
                                    <asp:Label ID="Label4" runat="server" Text="Socio Inicial:"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtCodigoI" CssClass="col-9" runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCodigoI"
                                        FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCodigoI">
                                    </asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-6">
                                    <asp:Label ID="Label5" runat="server" Text="Socio Final:"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtCodigoF" runat="server" CssClass="col-9"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtCodigoF"
                                        FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCodigoF">
                                    </asp:FilteredTextBoxExtender>
                                </div>
                            </div>

                        </div>
                        <div class="col-3 caja" id="divreprogramados" runat="server">
                            <asp:CheckBox ID="chkReprogramados" runat="server" Text="Cred. Reprogramados" TextAlign="Left" CssClass="configuracionControles" Checked="false" OnCheckedChanged="chkReprogramados_CheckedChanged" AutoPostBack="true" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <asp:Panel ID="Panel_Numcredito" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-4">
                                <asp:Label ID="Label18" runat="server" Text="Número Crédito:"></asp:Label>
                            </div>
                            <div class="col-6">
                                <asp:TextBox ID="txtnumcredito" runat="server" CssClass="col-3"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtnumcredito"
                                    FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtnumcredito">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </asp:Panel>
                    </div>

                    <asp:Panel ID="Panel1" CssClass="col-10 flex flex-wrap" runat="server">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-4">
                                <asp:Label ID="Label6" runat="server" Text="Tipo Consulta"></asp:Label>
                            </div>
                            <div class="col-6">
                                <asp:DropDownList ID="cmbEstadoCon" CssClass="col-9" AutoPostBack="true" OnSelectedIndexChanged="cmbEstadoCon_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                <asp:Label ID="lblestadorecepcion" runat="server" Text="" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-4">
                            <asp:Label ID="Label15" runat="server" Text="Sucursales"></asp:Label>
                        </div>
                        <div class="col-6">
                            <asp:DropDownList ID="ddlSucursales" CssClass="col-9" runat="server" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center">
                        <div class="col-5 caja" style="margin-top: 5px">
                            <asp:Button ID="cmdProcesar" CssClass="col-10 bg-high-blue" runat="server" OnClick="cmdProcesar_Click" Text="Procesar" OnClientClick="this.disabled = true ; this.value='Procesando...';" UseSubmitBehavior="false" />
                        </div>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label7" runat="server" Text="Estados" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <asp:DropDownList ID="cmbEstados" CssClass="col-10" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbEstados_SelectedIndexChanged"></asp:DropDownList>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-4">
                            <asp:Label ID="lblRecibe" runat="server" Text="Recibe :" ForeColor="#ff0066" Font-Bold="true" CssClass="txt-medium" Visible="false"></asp:Label>
                        </div>
                        <div class="col-6">
                            <asp:Label ID="lblauxSucEnvia" runat="server" Text="" Visible="false"></asp:Label>
                            <asp:DropDownList ID="ddlRecive" CssClass="col-9" runat="server" Visible="false" OnSelectedIndexChanged="ddlRecive_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <asp:Panel ID="Panel2" runat="server">
                        <div class="col-10 caja" style="margin-top: 5px">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-10">
                                    <asp:Label ID="Label9" runat="server" Text="Nombre Institución"></asp:Label>
                                </div>
                                <div class="col-10">
                                    <asp:TextBox ID="txtCodigoInst" runat="server" AutoPostBack="True" CssClass="col-1" OnTextChanged="txtCodigoInst_TextChanged"></asp:TextBox>
                                    <asp:DropDownList ID="cmbInstitucion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbInstitucion_SelectedIndexChanged" CssClass="col-8"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-10">
                                    <asp:Label ID="Label10" runat="server" Text="Fecha"></asp:Label>
                                </div>
                                <div class="col-10">
                                    <asp:TextBox ID="txtFechaEndoso" CssClass="col-5" runat="server"></asp:TextBox>
                                    <asp:CalendarExtender
                                        ID="txtFechaEndoso_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy"
                                        PopupButtonID="Image1" TargetControlID="txtFechaEndoso">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-10">
                                    <asp:Label ID="Label11" runat="server" Text="Monto"></asp:Label>
                                </div>
                                <div class="col-10">
                                    <asp:TextBox ID="txtMondoEndoso" CssClass="col-5" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <div class="col-10">
                                    <asp:Label ID="Label12" runat="server" Text="Motivo"></asp:Label>
                                </div>
                                <div class="col-10">
                                    <asp:TextBox ID="txtMotivoEndoso" CssClass="col-10" runat="server"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Label ID="Label14" runat="server" Text="Observaciones"></asp:Label>
                        <asp:TextBox ID="txtObservaciones" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-4">
                            <div class="col-10 caja">
                                <asp:Button ID="btnNuevo" runat="server" OnClick="btnNuevo_Click" CssClass="col-10" Text="Nuevo" />
                            </div>
                        </div>
                        <div class="col-4">
                            <div class="col-10 caja">
                                <asp:Button ID="cmdGrabar" runat="server" OnClick="cmdGrabar_Click" CssClass="col-10" Text="Grabar" />
                            </div>
                        </div>

                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-4">
                            <div class="col-10 caja">
                                <asp:Button ID="btnImprimirPDF" runat="server" OnClick="btnImprimirPDF_Click" CssClass="col-10" Text="Generar PDF" />
                            </div>
                        </div>
                        <div class="col-4">
                            <div class="col-10 caja">
                                <asp:Button ID="btnBuscarActas" runat="server" OnClick="btnBuscarActas_Click" CssClass="col-10" Text="Buscar Acta" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <asp:LinkButton ID="LinkButton2" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelBR" Drag="true"
                OkControlID="btnOkayBR" PopupControlID="pnlBuscarRecepcion"
                TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayBR" value="Done" type="button" />
                <input id="btnCancelBR" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarRecepcion" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton7" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender10" TargetControlID="LinkButton7"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkSeries" CancelControlID="btnCancelPRECANCRED"
                PopupControlID="dvActasControlPag" runat="server">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkSeries" type="button" value="Done" />
                <input id="btnCancelPRECANCRED" type="button" value="Cancel" />
            </div>

            <div id="dvActasControlPag" class="modal" runat="server">
                <div class="modal-container col-4">
                    <div class="modal-header" id="Div4">
                        <div>
                            <h2>Impresión de Acta</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelPC();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">

                            <div class="col-10 flex flex-just-center" style="margin: 5px 0;">
                                <asp:Button ID="btnImpPDFcontrolPag" runat="server" Text="IMPRIMIR" OnClientClick="this.disabled = true ; this.value='Imprimiendo...';" UseSubmitBehavior="false" CssClass="botonesGrandesFormularios" OnClick="btnImpPDFcontrolPag_Click" />
                            </div>
                        </div>
                    </div>

                </div>

            </div>

            <asp:LinkButton ID="LinkButtonDOCUPDF" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUPDF" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUPDF" Drag="true"
                OkControlID="btnOkayDOCUPDF" PopupControlID="PanelDOCUPDF"
                TargetControlID="LinkButtonDOCUPDF">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUPDF" value="Done" type="button" />
                <input id="btnCancelDOCUPDF" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUPDF" type="hidden" />
            <div id="PanelDOCUPDF" style="display: none">
                <iframe id="IframeDOCUPDF" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimirPDF" />
            <asp:PostBackTrigger ControlID="btnImpPDFcontrolPag" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

