<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="IngresoDocumentos.aspx.cs" Inherits="Documentologia_IngresoDocumentos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtCodigoSocio.UniqueID %>", "");
        }

        function cargardatos() {
            __doPostBack("<%= txtCodigoSocio.UniqueID %>", "");
        }

        function previewFile() {

            var preview = document.querySelector('#<%=Image1.ClientID %>');
            var file = document.querySelector('#<%=FileUpload1.ClientID %>').files[0];
            var reader = new FileReader();

            reader.onloadend = function () {
                preview.src = reader.result;
            }

            if (file) {
                reader.readAsDataURL(file);
            } else {
                preview.src = "";
            }
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table>
                <tr>
                    <td align="center">
                        <asp:Label ID="Label1" runat="server" Text="BUSQUEDA E INGRESO  DE DOCUMENTOS" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
            </table>
            <table>
                <tr>
                    <td valign="top" style="width: 550px">
                        <table width="100%">
                            <tr>
                                <td>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label2" runat="server" Text="SOCIO: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" Width="50px" AutoPostBack="True" OnTextChanged="txtCodigoSocio_TextChanged" OnClick="limpiar()"></asp:TextBox>
                                                <asp:Button ID="btnBuscarSocio" runat="server" CssClass="botonesAbrePopUp" OnClick="btnBuscarSocio_Click" Text="..." />
                                                <input id="Hiddeni" type="hidden" />
                                                <asp:Label ID="lblNombreSocio" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" Font-Size="12pt" ForeColor="#000066"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="ddlProcesoCodOpcion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProcesoCodOpcion_SelectedIndexChanged" Width="100px"></asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlSubProCodigoSubOpcion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSubProCodigoSubOpcion_SelectedIndexChanged" Width="100px"></asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlGrupo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlGrupo_SelectedIndexChanged" Width="100px"></asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlDocumento" runat="server" AutoPostBack="True" Width="100px"></asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:Button ID="btnBusDocuSocios" runat="server" Text="Buscar" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="botonesFormularios" OnClick="btnBusDocuSocios_Click" Width="90px" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <div id="divScroll" onscroll="saveScrollPos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                        <asp:GridView ID="grdDocumentosSocio" runat="server" CssClass="mGrid" Width="100%" AutoGenerateColumns="False" OnRowCommand="grdDocumentosSocio_RowCommand" EmptyDataText="No existen documentos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Proceso" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProcesoCodigoGRDDOCSOCIO" Text='<%# Eval("PROCESO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="SubProceso" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSubProcesoCodigoGRDDOCSOCIO" Text='<%# Eval("SUB_PROCESO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Des.Proceso">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProcesoGRDDOCSOCIO" Text='<%# Eval("DESCRIPCION_PROCESO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Des.Sub.Proceso">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSubprocesoGRDDOCSOCIO" Text='<%# Eval("DESCRIPCION_SUBPROCESO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.<br>Grupo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoGrupoGRDDOCSOCIO" Text='<%# Eval("CODIGO_GRUPO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Grupo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblGrupoGRDDOCSOCIO" Text='<%# Eval("GRUPO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.<br>Doc.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoDocumentoGRDDOCSOCIO" Text='<%# Eval("CODIGO_DOCUMENTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Docu.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocumentoGRDDOCSOCIO" Text='<%# Eval("DOCUMENTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Num.<br>Ope.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNumOperacionGRDDOCSOCIO" Text='<%# Eval("NUMERO_OPERACION") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Socio" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoSocioGRDDOCSOCIO" Text='<%# Eval("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Carga">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaCargaGRDDOCSOCIO" Text='<%# Eval("FECHA_CARGA") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Vigencia">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaVigenciaGRDDOCSOCIO" Text='<%# Convert.ToDateTime(Eval("FECHA_VIGENCIA")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Observaciones" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblObservacionesGRDDOCSOCIO" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="Ver_Documento" Text="Ver Docu.">
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:DropDownList ID="ddlProcesoCodigoOpDocu" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProcesoCodigoOpDocu_SelectedIndexChanged" Visible="False"></asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <div style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll; display:none">
                                        <asp:GridView ID="grdDocumentos" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="mGrid" OnRowCommand="grdDocumentos_RowCommand" EmptyDataText="No hay registros.." Visible="False">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod.Opción" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodOpcionGRDDOC" Text='<%# Eval("PROCESO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.SubOpción" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodSubOpcionGRDDOC" Text='<%# Eval("SUB_PROCESO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Grupo" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodGrupoGRDDOC" Text='<%# Eval("CODIGO_GRUPO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción Grupo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionGRDDOC" Text='<%# Eval("DESCRIPCION_GRUPO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Des.SubGrupo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionSubGrupoGRDDOC" Text='<%# Eval("DESCRIPCION_SUBPROCESO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod.Documento" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoDocumentoGRDDOC" Text='<%# Eval("CODIGO_DOCUMENTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción Docu.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionDocumentoGRDDOC" Text='<%# Eval("DESCRIPCION_DOCUMENTO") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Días Validez" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDiasValidezGRDDOC" Text='<%# Eval("DIAS_VALIDEZ_DOCU") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="Ver_Documento" Text="Ver Docu.">
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>

                                                <asp:ButtonField CommandName="Carga_Documento" Text="Cargar Docu.">
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top" style="width: 550px">
                        <table>
                            <tr>
                                <td style="width: 200px" align="center">
                                    <asp:Label ID="Label3" runat="server" Font-Size="9pt" Text="Fecha de Carga"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblFechaCarga" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" Font-Size="9pt" ForeColor="#000066"></asp:Label>
                                </td>
                                <td style="width: 200px" align="center">
                                    <asp:Label ID="Label4" runat="server" Font-Size="9pt" Text="Fecha Vigencia"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblFechaVigencia" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" Font-Size="9pt" ForeColor="#000066"></asp:Label>
                                </td>
                                <td style="width: 300px">

                                    <asp:Label ID="Label5" runat="server" Font-Size="9pt" Text="Nombre del Documento"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblNombreDocumento" runat="server" Font-Bold="True" Font-Names="Adobe Fan Heiti Std B" Font-Size="9pt" ForeColor="#000066"></asp:Label>
                                </td>
                            </tr>
                        </table>
                        <iframe id="IframePDF" runat="server"
                            style="width: 500px; height: 400px;"></iframe>
                        <asp:Image ID="imgImagenes" runat="server" Height="400px" Width="500px" ToolTip="Imagen" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Label ID="lblCodigoOpcion" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblCodigoSubOpcion" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblCodigoGrupo" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblCodigoDucumento" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblDescripGrupo" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblDescripDocu" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblNumeroOperacion" runat="server" Visible="False"></asp:Label>
                    </td>
                </tr>
            </table>

            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar"
                PopupControlID="pnlCargaBusqueda" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlCargaBusqueda" runat="server" BackColor="#2471A3" Width="400px" BorderColor="#000066">
                <div id="Div1" style="width: 400px; text-align: center" class="popup_Container">
                    <div class="popup_Titlebar" id="Div3" style="text-align: center; width: 100%">
                        <div style="text-align: center; width: 100%; color: white; font-size: 12px">
                            CARGA DE ARCHIVOS
                        </div>
                    </div>

                    <table width="100%">
                        <tr>
                            <td align="center" colspan="2">
                                <asp:Image ID="Image1" runat="server" Width="100px" Height="120px" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:FileUpload ID="FileUpload1" onchange="previewFile(this)" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>

                                <asp:Label ID="Label6" runat="server" Text="Fecha Vigencia: "></asp:Label>

                            </td>
                            <td>

                                <asp:TextBox ID="txtFechaVigencia" runat="server" Width="70px"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskFechaI" runat="server" TargetControlID="txtFechaVigencia" Mask="99/99/9999" MessageValidatorTip="true"
                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                <asp:CalendarExtender ID="txtFechaVigencia_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaVigencia" />

                            </td>
                        </tr>
                        <tr>
                            <td>

                                <asp:Label ID="Label7" runat="server" Text="Observaciones: "></asp:Label>

                            </td>
                            <td>

                                <asp:TextBox ID="txtObservacionesDocumento" runat="server" Height="50px" TextMode="MultiLine" Width="200px"></asp:TextBox>

                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <table width="100%">
                                    <tr>
                                        <td align="center">
                                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="botonesFormularios" Height="35px" Width="100px" />
                                        </td>
                                        <td colspan="3" align="center">
                                            <asp:Button ID="btnSaliIngreImagen" runat="server" Text="Salir" CssClass="botonesFormularios" Height="35px" Width="100px" OnClick="btnSaliIngreImagen_Click" />
                                            <input id="btnOkpnlBuscar" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Label ID="lblMensajeError" runat="server" ForeColor="DarkRed" Font-Names="Adobe Fan Heiti Std B" Font-Size="12pt"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
            </asp:Panel>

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
                    style="height: 500px; width: 900px;" scrolling="auto"></iframe>
            </div>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGuardar" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
