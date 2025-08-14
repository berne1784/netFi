<%@ Page Language="C#" Title="Administración de Billetera" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AdministradorBilletera.aspx.cs" Inherits="BilleteraElectronica_AdministradorBilletera" UICulture="es" Culture="es-MX"%>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    
    <script type="text/javascript">

        function CargarDatos() {
            
        }
        function NewExpanseOkay() {
           
        }

        function cancelB() {
            window.parent.document.getElementById('btnCancelpnl').click();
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" /> 
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox3" runat="server" />

            <div class="col-10 caja">
                
                    <fieldset>
                        <legend>ADMINISTRACIÓN DE BILLETERA ELECTRÓNICA:</legend> 
                          <div class="col-10 caja">
                            <div class="col-10  flex flex-wrap flex-align-items-center">
                                <div class="col-2">
                                    <asp:Label ID="Label2" runat="server" Text="Tipo de Búsqueda" Font-Bold></asp:Label>
                                    <br/>
                                    <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" CssClass="txt-small">                            
                                        <asp:ListItem Value="ID">Identificación</asp:ListItem>
                                        <asp:ListItem Value="SO">Código de Socio</asp:ListItem>
                            
                                    </asp:RadioButtonList>
                                </div>

                                <div class="col-1">
                                    <asp:Label ID="Label12" runat="server" Text="Filtro: "></asp:Label>
                                </div>

                                <div class="col-2">
                                    <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>

                                <div class="col-1 caja">
                                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                                </div>

                                <asp:Label ID="lblCodigoInstitucion" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" Visible="false"></asp:Label>
                                <asp:Label ID="lblEstado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" Visible="false"></asp:Label>
                    
                            </div>

                            <div class="col-10 " ID="div_table_inst" Visible="false" runat="server">
                                <asp:Label ID="lblRowANT" runat="server" Text="0" Visible="false"></asp:Label>
                                <div class="col-10 tablaFija" style="overflow-y: scroll; height: 280px" runat="server" id="div_table_inst_scroll">
                                    <asp:GridView ID="grdInstitucionesBilletera" CssClass="table" AutoGenerateColumns="false" Width="100%" EmptyDataText="No se ha encontrado ninguna Institución..."
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" runat="server" OnRowCommand="grdInstitucionesBilletera_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_INSTITUCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

								            <asp:TemplateField HeaderText="Establecimiento">
									            <ItemTemplate>
										            <asp:Label ID="lblNombreEstablecimiento" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_ESTABLECIMIENTO")%> '></asp:Label>
									            </ItemTemplate>
								            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Socio">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoSocioGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SOCIO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombre">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_INSTITUCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.I/RUC">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCedulaRucResponsableGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CEDULA_RUC_RESPONSABLE")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                                                

                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Vig.Ini">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaVigIniGRDINSBILL" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_VIGINCIA_INCIAL")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Vig.Fin">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaVigFinGRDINSBILL" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "FECHA_VIGENCIA_FINAL")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                               

                                            <asp:TemplateField HeaderText="#Cuenta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCuenNumeroCuentaGRDINSBILL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo Canal">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoCanal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_CANAL")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>   
                              
                            <div class="col-10">
                                <asp:Label ID="lblObservacion" runat="server" Text="Observación: "></asp:Label>
                                <asp:TextBox ID="txtObservacion" runat="server" CssClass="col-9"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-10 caja modal-content">
                            <asp:Button ID="btnEliminar" Text="Inactivar" OnClick="btnEliminar_Click" runat="server" CssClass="col-2"/>                        
                            <asp:Button id="btnNuevo" Text="Nueva Búsqueda" Onclick="btnNuevo_Click" runat="server" CssClass="col-2" />
                        </div>
                        <div class="col-2 caja">
                            
                        </div>
                    </fieldset>
                
            </div>

        </ContentTemplate>

    </asp:UpdatePanel>
</asp:Content>
