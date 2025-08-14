<%@ Page Title="Mantenimiento de Productos" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="producto.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Mantenimiento de Productos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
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
                </div>
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Productos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Código:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCod" runat="server" Font-Bold="True" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Código Referencia:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodRef" runat="server" Font-Bold="True" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtDesc" runat="server" Font-Bold="True" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="Unidad de Medida:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtUniMed" runat="server" Font-Bold="True" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" Text="Código del grupo:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodGru" runat="server" Font-Bold="True" CssClass="col-2" OnTextChanged="txtCodGru_TextChanged" AutoPostBack="True"></asp:TextBox>
                            <asp:DropDownList ID="ddlDescGru" runat="server" CssClass="col-7" Font-Bold="True" AutoPostBack="True" OnTextChanged="ddlDescGru_TextChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label8" runat="server" Text="Cta. Conta. Invent:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlCtaContaInv" runat="server" CssClass="col-9" Font-Bold="True" AutoPostBack="True"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label9" runat="server" Text="Referencia Producto:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtRefProd" runat="server" Font-Bold="True" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label10" runat="server" Text="Número de Unidades:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtnumUni" runat="server" Font-Bold="True" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label11" runat="server" Text="Vida Util:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtVidUtil" runat="server" Font-Bold="True" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label12" runat="server" Text="IVA:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlIVA" runat="server" Font-Bold="True" CssClass="col-3">
                                <asp:ListItem Value="0">NO</asp:ListItem>
                                <asp:ListItem Value="1">SI</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label13" runat="server" Text="Afecta Inventario:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlAfecInvent" runat="server" Font-Bold="True" CssClass="col-3">
                                <asp:ListItem Value="0">NO</asp:ListItem>
                                <asp:ListItem Value="1">SI</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label14" runat="server" Text="Cambia Descripción:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlCambiaDesc" runat="server" Font-Bold="True" CssClass="col-3">
                                <asp:ListItem Value="0">NO</asp:ListItem>
                                <asp:ListItem Value="1">SI</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label15" runat="server" Text="Fecha Ingreso:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFechIng" runat="server" Font-Bold="True" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10 flex flex-align-content-center flex-align-content-center">
                        <div class="col-2">
                            <asp:RadioButton ID="rcod" runat="server" Text="por Código   " GroupName="ban" Checked="True" CssClass="txt-small" />
                            <br />
                            <asp:RadioButton ID="rnom" runat="server" Text="por Descrip. " GroupName="ban" CssClass="txt-small" />
                        </div>

                        <div class="col-4">
                            <asp:TextBox ID="txtFiltro" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                        </div>

                        <div class="col-1">
                            <asp:Label ID="lblmensa" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" Height="250px" Width="520px" ScrollBars="Vertical">
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" Width="500px"
                                CssClass="grids" GridLines="None" OnRowCommand="GridView1_RowCommand">
                                <RowStyle CssClass="fila" />
                                <Columns>
                                    <asp:BoundField DataField="PROD_CODIGO" HeaderText="Código" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="5%" ItemStyle-Width="5%" FooterStyle-Width="5%" />
                                    <asp:BoundField DataField="PROD_DESCRIPCION" HeaderText="Descripción" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="CUE_CODIGO" HeaderText="Cuenta Contable" ItemStyle-HorizontalAlign="Center" />
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-HorizontalAlign="Center" />
                                </Columns>
                                <FooterStyle CssClass="pieTabla" />
                                <HeaderStyle CssClass="cabeceraTabla" />
                                <PagerStyle CssClass="paginadorTabla" />
                                <SelectedRowStyle CssClass="filaSeleccionada" />
                                <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />

                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <div style="display: none">
                <asp:TextBox ID="modo" runat="server" Visible="False"></asp:TextBox>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

