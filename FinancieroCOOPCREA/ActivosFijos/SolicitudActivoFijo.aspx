<%@ Page Language="C#" Title="Solicitud de Activo Fijo" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="SolicitudActivoFijo.aspx.cs" Inherits="ActivosFijos_SolicitudCompra" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
        function NewExpanseOkayf() {
            document.getElementById('<%=txtNumeroSolicitud.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            document.getElementById('<%=txtCodigoTipoDocumento.ClientID %>').value = window.parent.document.getElementById('HiddenD').value;
            __doPostBack("<%= txtNumeroSolicitud.UniqueID %>", "");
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
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDetalle();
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
    </script>
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Solicitud de Activo Fijo" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label5" runat="server" Text="Datos de la Solicitud" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label14" runat="server" Text="Número de Solicitud:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblNumeroSolicitud" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:TextBox ID="txtNumeroSolicitud" runat="server" style="display:none" OnTextChanged="txtNumeroSolicitud_TextChanged"></asp:TextBox>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="lblEtiquetaEstado" runat="server" Text="Estado:"></asp:Label>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="lblEstado" Visible="false" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:Label ID="lblEstadoDescripcion" Visible="true" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Tipo Documento:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoTipoDocumento" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddTipoDocumento" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddTipoDocumento_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Fecha:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="TxtFechaSolicitud" runat="server" CssClass="col-3" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaSolicitud" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="TxtFechaSolicitud_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaSolicitud" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                        <div class="col-2">
                            <asp:Label ID="Label13" runat="server" Text="Usuario Destino:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoUsuarioDestino" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlUsuarioDestino" AutoPostBack="true" CssClass="col-7" OnSelectedIndexChanged="ddlUsuarioDestino_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Motivo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtMotivo" runat="server" TextMode="MultiLine" Height="50px" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="col-7 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label11" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap">
                        <div class="col-3 caja">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-10" style="margin-top:5px">
                                    <asp:Label ID="Label7" runat="server" Text="Procesos"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtCodigoDepartamento" CssClass="col-2" runat="server"></asp:TextBox>
                                    <asp:DropDownList ID="ddlDepartamentos" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartamentos_SelectedIndexChanged"></asp:DropDownList>
                                    <asp:Label ID="lblCodigoTipoBodeguero" runat="server" Visible="false"></asp:Label>

                                </div>

                                <div class="col-10" style="margin-top:5px">
                                    <asp:Label ID="Label8" runat="server" Text="Usuarios Asigna"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtCodigoUsuario" CssClass="col-2" runat="server"></asp:TextBox>
                                    <asp:DropDownList ID="ddlUsuarios" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuarios_SelectedIndexChanged"></asp:DropDownList>
                                </div>

                                <div class="col-10" style="margin-top:5px">
                                    <asp:Label ID="Label10" runat="server" Text="Cuenta Contable"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtCodigoBien" CssClass="col-4" runat="server"></asp:TextBox>
                                    <asp:DropDownList ID="ddlBienesServicios" CssClass="col-5" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlBienesServicios_SelectedIndexChanged"></asp:DropDownList>
                                </div>

                                <div class="col-10" style="margin-top:5px">
                                    <asp:Label ID="Label6" runat="server" Text="Descripción"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtDescipcionDetalle" runat="server" CssClass="col-9" TextMode="MultiLine" Height="50px"></asp:TextBox>
                                </div>

                                <div id="divVersion" runat="server" class="col-10" style="margin-top:5px">
                                    <asp:Label ID="Label16" runat="server" Text="Categorias"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlCategorias" CssClass="col-9" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCategorias_SelectedIndexChanged"></asp:DropDownList>
                                </div>

                                <div id="divSoftware" runat="server" class="col-10" style="margin-top:5px">
                                    <asp:Label ID="Label15" runat="server" Text="Software"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlSoftware" CssClass="col-9" runat="server"></asp:DropDownList>
                                </div>

                                <div id="divAmortizacion" runat="server" class="col-10" style="margin-top:5px">
                                    <asp:Label ID="Label17" runat="server" Text="Amortización"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlAmortizacion" CssClass="col-9" runat="server">
                                        <asp:ListItem Selected="True" Value="0">Ninguno</asp:ListItem>
                                        <asp:ListItem Value="ME">Mensual</asp:ListItem>
                                        <asp:ListItem Value="AN">Anual</asp:ListItem>
                                        <asp:ListItem Value="PE">Perpetuo</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="col-10" style="margin-top:5px">
                                    <asp:Label ID="Label12" runat="server" Text="Cantidad"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtCantidad" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                                </div>

                                <div class="col-10" style="margin-top:5px">
                                    <asp:Label ID="Label9" runat="server" Text="Prioridad"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlPrioridad" CssClass="col-5" runat="server"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-10 flex flex-just-center" style="margin-top:5px">
                                <div class="col-5 caja">
                                    <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregar_Click" />
                                </div>
                            </div>
                        </div>
                        <div class="col-7 caja">
                            <div id="divDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grDetalleSolicitud" AutoGenerateColumns="false" Width="100%" CssClass="table" EmptyDataText="No existe detalle..."
                                    HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grDetalleSolicitud_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Departamento">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoDepartamentoGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_CODIGO")%> '></asp:Label>
                                                <asp:Label ID="lblDescripcionDepartamentoGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_DESCRIPCION")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoUsuarioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USUARIO_DESTINO")%> '></asp:Label>
                                                <asp:Label ID="lblDescripcionUsuarioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_NOMBRES")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Bienes">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoBienServicioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "GB_CODIGO")%> '></asp:Label>
                                                <asp:Label ID="lblDescripcionBienServicioGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "GB_DESCRIPCION")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cantidad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCantidadGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CANTIDAD")%> '></asp:Label>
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

                                        <asp:TemplateField HeaderText="Categoria">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoCategoriadGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_CATEGORIA")%> '></asp:Label>
                                                <asp:Label ID="lblDescripcionCategoriaGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_CATEGORIA")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Software">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSoftwareGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SOFTWARE")%> '></asp:Label>
                                                <asp:Label ID="lblDescripcionSoftwareGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_SOFTWARE")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Amortización">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmortizacionGRDDEP" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AMORTIZACION")%> '></asp:Label>
                                                <asp:Label ID="lblDescripcionAmortizacionGRDDEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_AMORTIZACION")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                            <ItemStyle ForeColor="Red" />
                                        </asp:ButtonField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblNewDetalle" runat="server"></asp:Label>
                            <asp:Label ID="lblNumeroGRID" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>

                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevo_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardar_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" CssClass="col-10" Text="Eliminar" OnClick="btnEliminar_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnBuscar" runat="server" CssClass="col-10" Text="Buscar" OnClick="btnBuscar_Click" />
                        <input id="Hiddeni" type="hidden" />
                        <input id="HiddenD" type="hidden" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnImprimir" runat="server" CssClass="col-10" Text="Imprimir" OnClick="btnImprimir_Click" />
                    </div>
                </div>
            </div>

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
                <iframe id="Iframe1" frameborder="0" runat="server"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimir"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
