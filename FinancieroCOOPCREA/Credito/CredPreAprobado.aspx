<%@ Page Language="C#" Title="Sujetos Preaprobados de credito" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CredPreAprobado.aspx.cs" Inherits="Credito_CredPreAprobados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
         Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
         function EndRequestHandler(sender, args) {
             setScrollPosSucursale();
         }

         function saveScrollPostSucursales() {
             try {
                 document.getElementById("<%=scrollListaPreAprobado.ClientID%>").value = document.getElementById("divLista").scrollTop;
            }
            catch (ex) { };
        }
         function setScrollPosSucursale() {
            try {
                document.getElementById("divLista").scrollTop = document.getElementById("<%=scrollListaPreAprobado.ClientID%>").value;
            }
            catch (ex1) { };
         }

    </script>
    <input type="hidden" id="scrollListaPreAprobado" name="scrollPosFactPend" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Créditos Pre Aprobados" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>                            
            </div>
            <div class="col-2 flex flex-just-center">
                <asp:Button ID="btnExportExcel" runat="server" Text="Exportar Excel" OnClick="btnExportExcel_Click" CssClass="fa-align-right" Visible="true"/>
            </div>     
            
            <div class="col-10 flex flex-just-center">
                <div class="col-8 caja">
                    <div id="divLista"  class="col-10 tablaFija" style="overflow-y: scroll; height: 500px">
                        <asp:GridView ID="grdListaCredPreAprobado" AutoGenerateColumns="False" Width="100%" OnRowCancelingEdit="grdListaCredPreAprobado_RowCancelingEdit" AllowSorting="true"
                            OnRowEditing="grdListaCredPreAprobado_RowEditing" OnRowUpdating="grdListaCredPreAprobado_RowUpdating" OnRowDataBound="grdListaCredPreAprobado_RowDataBound"
                            GridLines="None" CssClass="table" HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white" runat="server" DataKeyNames="id_secuencia"
                            AllowPaging="true" PageSize="50" PagerSettings-FirstPageText HorizontalAlign="Center" OnPageIndexChanging="grdListaCredPreAprobado_PageIndexChanging" >

                            
                            <PagerSettings 
                                FirstPageText="Primera" 
                                LastPageText="Última" 
                                NextPageText="Siguiente" 
                                PreviousPageText="Anterior" 
                                Mode="NumericFirstLast" 
                                Position="TopAndBottom" 
                                PageButtonCount="10"/>                            
                            
                            <PagerStyle BackColor="LightBlue" Height="30px" VerticalAlign="Bottom" HorizontalAlign="Center" BorderStyle="Groove" />


                            <Columns>
                                <asp:TemplateField HeaderText="ID">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIdCarga" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "id_secuencia")%> '></asp:Label>
                                    </ItemTemplate>                                    
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="COD ID SUJETO">
                                     <HeaderTemplate>
                                         <div>
                                            <strong style="color:white;">COD ID SUJETO</strong><br />
                                            <asp:TextBox ID="txtFiltroCodIdSujeto" runat="server" AutoPostBack="true" OnTextChanged="txtFiltroCodIdSujeto_TextChanged" Width="100%" />
                                        </div>
                                </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodIdSujeto" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cod_id_sujeto")%> '></asp:Label>
                                    </ItemTemplate>                                    
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="NOMBRE">
                                    <HeaderTemplate>
                                         <div>
                                             <strong style="color:white;">NOMBRES APELLIDOS</strong><br />
                                             <asp:TextBox ID="txtFiltroNombre" runat="server" AutoPostBack="true" OnTextChanged="txtFiltroNombre_TextChanged" Width="100%"></asp:TextBox>
                                         </div>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombre" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombre")%> '></asp:Label>   
                                    </ItemTemplate>                                    
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="CELULAR">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCelular" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "celular")%> '></asp:Label>
                                    </ItemTemplate>                                    
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ASIGNACIÓN CUPO">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAsignacionCupo" runat="server"  Text='<%# DataBinder.Eval(Container.DataItem, "asignacion_cupo")%> '></asp:Label>
                                    </ItemTemplate>                                    
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PLAZO MÁXIMO">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPlazoMaximo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "plazo_maximo")%> '></asp:Label>
                                    </ItemTemplate>                                    
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="AMPLIACIÓN PLAZO">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAmpliacionPlazo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ampliacion_plazo")%> '></asp:Label>
                                    </ItemTemplate>                                    
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="CANTÓN">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCanton" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "canton")%> '></asp:Label>
                                    </ItemTemplate>                                    
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="AGENCIA">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlAgencia" runat="server" Enabled="false" CssClass="col-5 txt-align-justify"></asp:DropDownList>
                                    </ItemTemplate>
                                    <EditItemTemplate>                                        
                                        <asp:DropDownList ID="ddlAgencia" runat="server" CssClass="col-5 txt-align-justify"></asp:DropDownList>
                                    </EditItemTemplate>                                    
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="OBSERVACIÓN">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtObservacion" CssClass="col-10 txt-align-left" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "observacion")%> '></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblObservacion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "observacion")%> '></asp:Label>
                                    </ItemTemplate>                                    
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ESTADO">                                                                        
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstadoGestion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "estado_gestion")%> '></asp:Label>
                                    </ItemTemplate>                                    
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Edit" ShowHeader="False" HeaderStyle-HorizontalAlign="Left">
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" CommandName="Update"><i class="fa fa-check txt-big color-algal-fuel" style="margin-right: 8px;"></i></asp:LinkButton>
                                        <asp:LinkButton ID="lnkCancel" runat="server" CausesValidation="False" CommandName="Cancel"><i class="fa fa-ban txt-big color-desire"></i></asp:LinkButton>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit" Visible="true"><i class="txt-big color-orange-hibiscus fa fa-pencil"></i></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>                       
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
