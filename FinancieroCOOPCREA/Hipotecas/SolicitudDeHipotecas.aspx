<%@ Page Title="Solicitud de Hipotecas" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SolicitudDeHipotecas.aspx.cs" Inherits="Hipotecas_SolicitudDeHipotecas" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc2" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        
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

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label3" runat="server" Text="Solicitud de Hipotecas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            
            <div class="col-10 flex flex-wrap" style="margin-top: 10px; padding: 10px;">
                <%-- Cabecera --%>
                <div class="col-10 flex flex-wrap flex-just-s-between caja">
                    <div class="flex flex-align-content-center">
                        <label class="txt-medium" style="margin-right: 10px;">Socio:</label>
                        <asp:TextBox ID="txtCodSocio" style="max-width: 50px;" Enabled="false" runat="server"></asp:TextBox>
                        <asp:TextBox ID="txtNombreSocio" Enabled="false" style="max-width: 300px; width: 300px;" runat="server"></asp:TextBox>
                        <asp:Button ID="btnAbrirModal" runat="server" Text="..." OnClick="btnAbrirModal_Click" />
                    </div>

                    <div class="flex flex-align-content-center">
                        <label class="txt-medium" style="margin-right: 10px;">No. Credito:</label>
                        <asp:TextBox ID="txtNoCredito" style="max-width: 100px;" Enabled="false" runat="server"></asp:TextBox>                        
                    </div>                    

                    <div class="flex flex-align-content-center">
                        <label class="txt-medium" style="margin-right: 10px;">Tipo de Credito:</label>
                        <asp:TextBox ID="txtTipoCredito" style="max-width: 300px; width: 300px;" runat="server" Enabled="false"></asp:TextBox>
                    </div>

                    <div class="flex flex-align-content-center">
                        <label class="txt-medium" style="margin-right: 10px;">Monto: $</label>
                        <asp:TextBox ID="txtMonto" style="max-width: 100px;" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                </div>

                <div class="col-10 flex flex-wrap" style="margin-top: 10px;">
                    <div class="col-5 flex flex-wrap caja">
                        <div class="col-10 flex flex-just-center" style="margin-bottom: 10px;">
                            <asp:Label ID="Label1" runat="server" Text="Seleccion de tipo de Minuta" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap">
                            <label class="txt-medium col-3" style="margin-right: 10px;">Tipo de Minuta:</label>
                            <asp:DropDownList ID="ddlTipoMinuta" style="max-width: 400px;" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoMinuta_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div class="col-10 flex flex-wrap" style="margin-top: 10px;" runat="server" id="precio" visible="true">
                            <label class="txt-medium col-3" style="margin-right: 10px;">Precio de Compraventa:</label>
                            <asp:TextBox ID="txtPrecioCompraVenta" CssClass="txt-align-right"
                                style="max-width: 100px;" 
                                runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtPrecioCompraVenta" ValidChars="."
                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender2_txtPrecioCompraVenta">
                            </asp:FilteredTextBoxExtender>
                        </div>

                        <div class="col-10 flex flex-wrap" style="margin-top: 10px;" runat="server" id="especificacion" visible="false">
                            <label class="txt-medium col-3" style="margin-right: 10px;">Especifique:</label>
                            <asp:TextBox ID="txtOtro" style="max-width: 400px; width: 400px;" runat="server"></asp:TextBox>
                        </div>

                        <div class="col-10 flex flex-wrap" style="margin-top: 10px;">
                            <label class="txt-medium col-3" style="margin-right: 10px;">Observaciones:</label>
                            <asp:TextBox ID="txtObservaciones" style="max-width: 400px; width: 400px;" runat="server"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-2 flex flex-wrap caja">
                        <div class="col-10 flex flex-just-center"style="margin-bottom: 10px;">
                            <asp:Label ID="Label2" runat="server" Text="Digitalizacion de Documentos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-just-center caja">
                            <asp:Button ID="btnDigitalizar" CssClass="col-10" OnClick="btnDigitalizar_Click" runat="server" Text="DIGITALIZAR" />
                        </div>
                    </div>

                    <div class="col-2 flex flex-wrap">
                        <div class="col-10 flex flex-just-center caja">
                            <asp:Button ID="btnLimpiar" OnClick="btnLimpiar_Click" CssClass="col-10" runat="server" Text="LIMPIAR" />
                        </div>
                        <div class="col-10 flex flex-just-center caja">
                            <asp:Button ID="btnEnviarSolicitud" CssClass="col-10" OnClick="btnEnviarSolicitud_Click" runat="server" Text="GRABAR SOLICITUD" />
                        </div>
                    </div>
                </div>               
            </div>    
            
            <div id="Panel1" visible="false" runat="server" class="modal">
                <div class="modal-container" style="min-width: 700px !important;">
                    <div class="modal-header">
                        Búsqueda de Créditos por Socio

                        <label for="MainContent_btnCerrarModal" class="fa fa-close modal-close"></label>
                        <asp:Button ID="btnCerrarModal" runat="server" OnClick="btnCerrarModal_Click" style="display: none;"/>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap">
                            <div class="col-2">
                                <asp:RadioButton ID="rnom" runat="server" Text="por Nombre   " Checked="True" CssClass="txt-small" GroupName="ban" />
                                <br />
                                <asp:RadioButton ID="rced" runat="server" Text="por Cédula   " CssClass="txt-small" GroupName="ban" />
                                <br />
                                <asp:RadioButton ID="rcod" runat="server" Text="por Código   " CssClass="txt-small" GroupName="ban" />
                            </div>
                            <div class="col-4 flex flex-wrap flex-just-s-between">
                                <div>
                                    <asp:TextBox ID="txtFiltro" runat="server"></asp:TextBox>
                                </div>
                                <div>
                                    <asp:Button ID="btnBuscarSocio" runat="server" OnClick="btnBuscarSocio_Click" Text="Buscar" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="False" CssClass="bg-high-blue" />
                                </div>
                            </div>
                        </div>

                        <div class="tablaFija" style="overflow-y: scroll; max-height: 150px; margin-top: 10px;">
                            <asp:GridView ID="GridView1" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                OnRowCommand="GridView1_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo Socio">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNumCuenta" runat="server" Height="25px" ReadOnly="true"
                                                Text='<%# Eval("codigo_socio") %>' Width="87px"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Nombres">
                                        <ItemTemplate>
                                            <asp:Label ID="txtNombresSocio" runat="server" Height="25px" ReadOnly="true"
                                                Text='<%# Eval("nombres") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="mcli_numero_id" HeaderText="Num. ID" />
                                    <asp:BoundField DataField="codigo_socio" HeaderText="Codigo Socio" />
                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>

                        
                        <h1 runat="server" visible="false" id="lblListadoCred" class="txt-medium" style="margin-top: 10px;">Listado Creditos</h1>
                        <div id="pcred" runat="server" style="max-height: 300px; width: 100%; overflow: auto;" class="tablaFija">                                

                                <asp:GridView ID="grdCreditos"
                                    runat="server"
                                    AutoGenerateColumns="False"
                                    CssClass="table col-10"
                                    GridLines="None"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    Width="100%"
                                    OnRowCommand="grdCreditos_RowCommand">
                                    <Columns>
                                        <asp:BoundField HeaderText="Tip.Soc" DataField="CODIGO_TIPO_CLI" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Socio" DataField="DESCRIPCION_TIPO_SOCIO" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Cod.Prod" DataField="CODIGO_PRODUCTO" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Prod">
                                            <ItemTemplate>
                                                <asp:Label ID="txtProductoGrid" runat="server" Height="25px" ReadOnly="true"
                                                    Text='<%# Eval("DESCRIPCION_PRODUCTO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Cod.Moned" DataField="CODIGO_MONEDA" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Moneda" DataField="DESCRIPCION_MONEDA" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Num.Cred">
                                            <ItemTemplate>
                                                <asp:Label ID="txtNumCredGrd" runat="server" Height="25px" ReadOnly="true"
                                                    Text='<%# Eval("NUMERO_CREDITO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cant.Sol">
                                            <ItemTemplate>
                                                <asp:Label ID="txtCantSoli" runat="server" Height="25px" ReadOnly="true"
                                                    Text='<%# Eval("CANT_SOLI") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Fecha" DataField="FECHA_CREDITO" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Cuenta#" DataField="CUEN_NUMERO_CUENTA" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Notif" DataField="NOTIFICACIONES" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="C. Judi" DataField="COSTO_JUDICIAL" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Gestion Cobro" DataField="GESTION_COBRO" ItemStyle-HorizontalAlign="Center" Visible="false">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Est.Cred" DataField="ESTADO_CRED" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:ButtonField CommandName="selecc" Text="Seleccionar" />
                                    </Columns>
                                </asp:GridView>

                            </div>
                    </div>
                </div>
            </div>

            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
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
            <div id="PanelDOCUFIN" style="display: none">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
