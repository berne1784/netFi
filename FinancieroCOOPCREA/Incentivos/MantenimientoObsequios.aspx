<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoObsequios.aspx.cs" Inherits="Incentivos_MantenimientoObsequios" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoProducto.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            NombreProducto();
        }

        function NombreProducto() {
             var txt1 = document.getElementById('<%=txtCodigoProducto.ClientID%>').value;
            if (txt1.length != 0) {
<%--                __doPostBack("<%= btnBuscaNombreProducto.UniqueID %>", "");--%>
            }
        }

        function previewFileD1() {

            var preview = document.querySelector('#<%=ImgFoto.ClientID %>');
            var file = document.querySelector('#<%=FileUploadFoto.ClientID %>').files[0];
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

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }

        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop = document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" CssClass="txt-medium" runat="server" Text="OBSEQUIOS" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label10" runat="server" Text="Ingreso de Datos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Código Obsequio: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodObsequio" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCodObsequio_FilteredTextBoxExtender" runat="server"
                                TargetControlID="txtCodObsequio" FilterType="Numbers">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label12" runat="server" Text="Producto:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodigoProducto" CssClass="col-3" OnBlur="NombreProducto();" runat="server"></asp:TextBox>
<%--                            <asp:Button ID="btnBuscaProducto" runat="server" Text="..." OnClick="btnBuscaProducto_Click" />
                            <asp:Button ID="btnBuscaNombreProducto" runat="server" Text="Button" style="display:none" OnClick="btnBuscaNombreProducto_Click" />
                            <asp:Label ID="lblNombreProducto" runat="server"></asp:Label>
                            <input id="Hiddeni" type="hidden" />--%>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Descripción: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtDescripObsequio" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Valor: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtValObsequio" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="Tipo:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlTipoObsequio" CssClass="col-9" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label8" runat="server" Text="Predeterminado:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtPredeterminado" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label9" runat="server" Text="Orden:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtOrden" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label13" runat="server" Text="Estado:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="col-2">
                                <asp:ListItem Selected="True" Value="A">Activo</asp:ListItem>
                                <asp:ListItem Value="I">Inactivo</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Foto:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Image ID="ImgFoto" Width="30%" runat="server" />
                            <br />
                            <asp:FileUpload ID="FileUploadFoto" onchange="previewFileD1(this)" runat="server" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                        </div>
                    </div>

                </div>

                <div class="col-6 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label11" runat="server" Text="Listado de Obsequios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <div class="col-1">
                            <asp:Label ID="Label7" runat="server" Text="Tipo:"></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:DropDownList ID="ddlTipoObsequioBusqueda" runat="server" CssClass="col-9" OnSelectedIndexChanged="ddlTipoObsequioBusqueda_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top:5px">
                        <div id="divScroll" onscroll="saveScrollPos();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdObsequio" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" 
                                AutoGenerateColumns="False" OnRowCommand="grdObsequio_RowCommand" Width="100%" EmptyDataText="No se ha encontrado ningun registro...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodObsequioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OBSEQUIO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripObsequioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValorObsequioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_EQUIVALENCIA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Predeterminado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPredeterminadoObsequioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PREDETERMINADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProductoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROD_CODIGO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

<%--                                    <asp:TemplateField HeaderText="Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionProductoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PROD_DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>

                                    <asp:TemplateField HeaderText="Orden">
                                        <ItemTemplate>
                                            <asp:Label ID="lblOrdenObsequioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ORDEN") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO") %>'></asp:Label>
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
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblGuardaActualiza" runat="server" Visible="false"></asp:Label>
                <asp:Label ID="lblByteImagen" runat="server"></asp:Label>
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
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGuardar" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
