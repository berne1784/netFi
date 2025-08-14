<%@ Page Language="C#" Title="Ingreso de Alertas" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="AprobarExcepcionesLicitudes.aspx.cs" Inherits="AprobarExcepcionesLicitudes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtNroSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtNroSocio.UniqueID %>", "");
        }
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
       
       
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
    </script>
    <input type="hidden" id="scrollPosAlertas" name="scrollPosAlertas" value="0" runat="server" />
    <input type="hidden" id="scrollPosBuscaAlertas" name="scrollPosBuscaAlertas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="APROBACIÓN DE EXCEPCIONES PARA LA GENERACIÓN DE LICITUDES DE FONDOS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja  flex-just-center">
                    <fieldset style="width: 100%">
                        <legend class="etiquetaCabeceraFormulario">Ingreso de Información</legend>
                        <div class="col-8 flex flex-wrap">
                            <div class="col-10 flex flex-wrap" style="margin-top: 10px">
                                <div class="col-2">
                                    <asp:Label ID="Label3" runat="server" Text="Socio: "></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtNroSocio" runat="server" OnTextChanged="txtNroSocio_TextChanged" AutoPostBack="True" CssClass="col-2"></asp:TextBox>

                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" FilterType="Numbers"
                                        runat="server" TargetControlID="txtNroSocio">
                                    </asp:FilteredTextBoxExtender>
                                    <asp:TextBox ID="txtNombreSocio" runat="server" Enabled="False" CssClass="col-7"></asp:TextBox>
                                </div>
                                <div class="col-2">
                                    <asp:Button ID="btnBuscarSocio" runat="server" Text="..." />
                                    <asp:ModalPopupExtender ID="btnBuscarSocio_ModalPopupExtender" runat="server"
                                        BackgroundCssClass="ModalPopupBG"
                                        CancelControlID="btnCanceli" OkControlID="btnOkayi"
                                        PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                                        TargetControlID="btnBuscarSocio">
                                    </asp:ModalPopupExtender>
                                    <input id="Hiddeni" type="hidden" />
                                </div>
                            </div>                          
                             <div class="col-10 flex flex-wrap" style="margin-top: 10px">
                                <div class="col-2">
                                    <asp:Label ID="Label6" runat="server" Text="Identificacion : "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtNumeroID" runat="server" Enabled="False" CssClass="col-7"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap" style="margin-top: 10px">
                                <div class="col-2">
                                    <asp:Label ID="Label2" runat="server" Text="Cupo Mensual: "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCupoMensual" runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" FilterType="Numbers"
                                        runat="server" TargetControlID="txtCupoMensual">
                                    </asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="col-10 flex flex-wrap" style="margin-top: 10px">
                                <div class="col-2">
                                    <asp:Label ID="lblFechaDesde" runat="server" Text="Fecha Desde: "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtFechaDesde" runat="server" CssClass="col-3"></asp:TextBox>
                                    <asp:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaDesde">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image1" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                    <asp:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaDesde" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="">
                                    </asp:MaskedEditExtender>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 10px">
                                <div class="col-2">
                                    <asp:Label ID="Label4" runat="server" Text="Fecha Hasta: "></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtFechaHasta" runat="server" CssClass="col-3"></asp:TextBox>
                                    <asp:CalendarExtender ID="CalendarExtender2" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaHasta">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image2" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                    <asp:MaskedEditExtender ID="MaskedEditExtender2" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaHasta" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="">
                                    </asp:MaskedEditExtender>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 10px">
                                <div class="col-2 flex flex-wrap flex-just-center">
                                    <asp:Button ID="btnNuevo" runat="server" Visible="true" CssClass="col-10" OnClick="btnNuevo_Click" Text="Nuevo" />
                                </div>
                                <div class="col-2 flex flex-wrap flex-just-center">
                                    <asp:Button ID="btnEliminar" runat="server" Visible="true" CssClass="col-10" OnClick="btnEliminar_Click" Text="Eliminar" />
                                </div>
                                <div class="col-2 flex flex-wrap flex-just-center">
                                    <asp:Button ID="btnGuardar" runat="server" Visible="true" CssClass="col-10" OnClick="btnGuardar_Click" Text="Grabar" />
                                </div>
                                <asp:Label ID="lblEstado" runat="server" Text="" Visible="false" ></asp:Label>
                                <asp:Label ID="lblAuxNumRegistro" runat="server" Text="" Visible="false" ></asp:Label>
                            </div>
                        </div>
                </div>


                <div class="col-5 caja flex-wrap">
                  
                    <fieldset style="width: 100%">
                        <legend class="etiquetaCabeceraBusqueda">DATOS</legend>
                        <div style="width: 100%; height: 250px; overflow: scroll;">
                            <asp:GridView ID="grdDatos" runat="server" AutoGenerateColumns="False" CellPadding="4" CssClass="table" GridLines="None" OnRowCommand="grdDatos_RowCommand" Width="100%" EmptyDataText="No hay datos">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:TemplateField ItemStyle-Width="87px" HeaderText="Codigo_Socio" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigo" Text='<%# Eval("codigo_socio") %>' Width="87px" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Nombres">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombres" Text='<%# Eval("nombres") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cupo Mensual">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCupoMensual" Text='<%# Eval("cupo_mensual") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                   
                                    <asp:TemplateField HeaderText="Fecha Inicial" >
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaInicial" Text='<%# Convert.ToDateTime(Eval ("fecha_desde")).ToString("dd/MM/yyyy") %>'  runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Fecha Fin" >
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaSalida" Text='<%# Convert.ToDateTime(Eval ("fecha_hasta")).ToString("dd/MM/yyyy") %>'   runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>      
                                     <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstado" Text='<%# Eval("DES_ESTADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>   
                                     <asp:TemplateField HeaderText="CodEstado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodEstado" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>   
                                      <asp:TemplateField HeaderText="NumRegistro" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumRegistro" Text='<%# Eval("num_registro") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:ButtonField CommandName="Seleccionar" Text="Seleccionar" ItemStyle-HorizontalAlign="Center">
                                        <ControlStyle ForeColor="#000099" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:ButtonField>

                                  
                                </Columns>
                                <EditRowStyle BackColor="#2461BF" />
                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#EFF3FB" />
                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                            </asp:GridView>
                        </div>
                    </fieldset>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnCanceli" value="Cancel" type="button" />
                <input id="btnOkayi" value="Cancel" type="button" />
            </div>
            <div id="Div1" style="display: none;">
                <iframe id="Iframe4" frameborder="0" src="../ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
