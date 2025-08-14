<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="Boletos.aspx.cs" Inherits="Mantenimiento_Boletos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function Cancelari() {
        }

        function NewExpanseOkayf() {
            document.getElementById('<%=txtCodigoCampania.ClientID %>').value = window.parent.document.getElementById('HiddenNS').value;

            __doPostBack("<%= txtCodigoCampania.UniqueID %>", "");

        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Ingeso y Mantenimiento de Campañas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label10" runat="server" Text="Datos de la Campaña" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Código de Campaña:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoCampana" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:TextBox ID="txtCodigoCampania" runat="server" AutoPostBack="true" style="display:none" OnTextChanged="txtCodigoCampania_TextChanged"></asp:TextBox>
                            <input id="HiddenNS" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Referencia:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtReferencia" runat="server" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Fecha Desde:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFechaDesde" runat="server" CssClass="col-5"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="txtFechaDesde" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaDesde_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaDesde" />
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Fecha Hasta:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFechaHasta" CssClass="col-5" runat="server"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaHasta" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="CalendarExtender1_txtFechaHasta" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaHasta" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-5">
                            <asp:Label ID="Label7" runat="server" Text="Condiciones Para Ganar"></asp:Label>
                            <asp:TextBox ID="txtCondiciones" runat="server" TextMode="MultiLine" Height="50px" CssClass="col-9"></asp:TextBox>
                        </div>
                        <div class="col-5">
                            <asp:Label ID="Label8" runat="server" Text="Políticas"></asp:Label>
                            <asp:TextBox ID="txtPoliticas" runat="server" TextMode="MultiLine" Height="50px" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label9" runat="server" Text="Premios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Premios:"></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:DropDownList ID="ddlPremios" CssClass="col-9" runat="server"></asp:DropDownList>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label12" runat="server" Text="Orden"></asp:Label>
                        </div>
                        <div class="col-1">
                            <asp:TextBox ID="txtOrden" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" CssClass="col-10" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" ScrollBars="Vertical" runat="server" Width="100%" Height="200px" CssClass="tablaFija">
                            <asp:GridView ID="grdPremiso" AutoGenerateColumns="false" CssClass="table" Width="100%"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdPremiso_RowCommand" runat="server" EmptyDataText="No existen registros...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoPremioGRDPRE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_OBSEQUIO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Premio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionPremioGRDPRE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Orden">
                                        <ItemTemplate>
                                            <asp:Label ID="lblOrdenPremioGRDPRE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ORDEN")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                        <ItemStyle ForeColor="Red" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>

                <div style="display: none">
                    <asp:Label ID="lblNewDetalle" runat="server"></asp:Label>
                    <asp:Label ID="lblNumeroGRID" runat="server"></asp:Label>
                </div>

                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                    </div>
                </div>
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none" />
            <asp:LinkButton ID="lnkBuscarCampania" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelA" Drag="true"
                OkControlID="btnOkayA" PopupControlID="pnlBuscarCampania"
                TargetControlID="lnkBuscarCampania">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayA" value="Done" type="button" />
                <input id="btnCancelA" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarCampania" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
