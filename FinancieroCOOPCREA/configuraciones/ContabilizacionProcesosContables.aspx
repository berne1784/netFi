<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ContabilizacionProcesosContables.aspx.cs" Inherits="configuraciones_ContabilizacionProcesosContables" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <style type="text/css">
        .auto-style40 {
            width: 536px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td align="center">

                        <asp:Label ID="Label1" runat="server" CssClass="etiquetaCabeceraFormulario" Text="CONTABILIZACIÓN DE PROCESOS CONTABLES"></asp:Label>

                    </td>
                </tr>
                
            </table>
            
            <table width="100%">
                <tr>
                    <td class="auto-style40">
                        <fieldset>
                            <legend>Tipos de Clientes</legend>
                            <table width="100%">
                                <tr>
                                    <td>
                                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="150px">
                                            <asp:GridView ID="GridView1" runat="server" CssClass="mGrid" AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Codigo">
                                                      <ItemTemplate>
                                                         <asp:Label ID="lblCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "")%> '></asp:Label>
                                                      </ItemTemplate>                                                         
                                                     </asp:TemplateField>

                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Descripción">
                                                      <ItemTemplate>
                                                         <asp:Label ID="lblDescripcionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "")%> '></asp:Label>
                                                      </ItemTemplate>                                                          
                                                    </asp:TemplateField>

                                                      <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Moneda">
                                                      <ItemTemplate>
                                                         <asp:Label ID="lblMonedaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "")%> '></asp:Label>
                                                      </ItemTemplate>                                                          
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                    <td>
                        <fieldset>
                            <table width="100%">
                                <tr>
                                    <td align="center">
                                        
                                        <asp:Button ID="Button1" runat="server" CssClass="botonesGrandesFormularios" Text="Elimina Proceso Asiganado a Transacción" />
                                        
                                    </td>                                    
                                </tr>
                                <tr>
                                    <td align="center">

                                        <asp:Button ID="Button2" runat="server" CssClass="botonesGrandesFormularios" Text="Eliminar Proceso Contable" />

                                    </td>
                                </tr>
                            </table>
                        </fieldset>

                    </td>
                    <td valign="top" align="right">

                        <asp:Button ID="btnRegresar" runat="server" BorderColor="#339933" BorderStyle="Double" CssClass="botonesFormularios" Font-Bold="True" Height="30px" OnClick="btnRegresar_Click" Text="REGRESAR" Width="100px" />

                    </td>
                </tr>
            </table>
            <table width="55%">
              <tr>
                <td> 
                  <fieldset>
                    <table>
                        <tr>
                            <td>

                                <asp:Label ID="Label2" runat="server" Text="T. DOC. : "></asp:Label>

                            </td>
                            <td>

                                <asp:TextBox ID="TextBox2" runat="server" Width="40px"></asp:TextBox>
                                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>

                            </td>
                            <td>

                                <asp:Label ID="Label3" runat="server" Text="Asient. Cont. Para : "></asp:Label>

                            </td>
                            <td>

                            </td>
                            <td>

                                <asp:Label ID="Label4" runat="server" Text="Periodo : "></asp:Label>

                            </td>
                            <td>

                                <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True">
                                </asp:DropDownList>

                            </td>
                            <td>

                                <asp:Label ID="Label5" runat="server" Text="Estado : "></asp:Label>

                            </td>
                            <td>

                                <asp:DropDownList ID="DropDownList2" runat="server" AutoPostBack="True">
                                </asp:DropDownList>

                            </td>
                        </tr>
                        <tr>
                            <td>

                                <asp:Label ID="Label6" runat="server" Text="CONCEPTO : "></asp:Label>

                            </td>
                        </tr>
                    </table>

                    <table>
                        <tr>
                            <td>

                                <asp:TextBox ID="TextBox3" runat="server" Height="50px" TextMode="MultiLine" Width="600px"></asp:TextBox>

                            </td>
                        </tr>
                    </table>
               </fieldset>                   
              </td>
             </tr>
           </table>

            <table width="100%">
                <tr>
                    <td>
                        <fieldset>
                            <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="150px">
                                <asp:GridView ID="GridView2" runat="server" CssClass="mGrid" AutoGenerateColumns="False">
                                    <Columns>
                                        <asp:TemplateField HeaderText="R" ItemStyle-Width="5px">
                                            <ItemTemplate> 
                                            <asp:CheckBox ID="chkSelecRGRD" runat="server" AutoPostBack="true"/>  <%--OnCheckedChanged="chkSelecciona_CheckedChanged"--%>
                                            </ItemTemplate>                                                                   
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Tipo Cuenta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodTipCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "")%> '></asp:Label>
                                                <asp:Label ID="lblNomTipCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "")%> '></asp:Label>
                                            </ItemTemplate>                                                         
                                            <ItemStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Cuenta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "")%> '></asp:Label>
                                                <asp:Label ID="lblNombreCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "")%> '></asp:Label>
                                            </ItemTemplate>                                                         
                                            <ItemStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Concepto">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "")%> '></asp:Label>                                                
                                            </ItemTemplate>                                                         
                                            <ItemStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>

                                         <asp:TemplateField HeaderText="D/C" ItemStyle-Width="40px">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlDevCredGRD" Width="40px" runat="server">
                                                    <asp:ListItem Value="D">D</asp:ListItem>
                                                    <asp:ListItem Value="C">C</asp:ListItem>                                                                                                                                
                                                </asp:DropDownList></ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="C" ItemStyle-Width="5px">
                                                <ItemTemplate> 
                                                <asp:CheckBox ID="chkSeleccionaCGRD" runat="server" AutoPostBack="true"/>  <%--OnCheckedChanged="chkSelecciona_CheckedChanged"--%>
                                               </ItemTemplate>                                                                   
                                            </asp:TemplateField>

                                             <asp:TemplateField HeaderText="DG" ItemStyle-Width="5px">
                                                <ItemTemplate> 
                                                <asp:CheckBox ID="chkSeleccionaDGGRD" runat="server" AutoPostBack="true"/>  <%--OnCheckedChanged="chkSelecciona_CheckedChanged"--%>
                                               </ItemTemplate>                                                                   
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="DI" ItemStyle-Width="5px">
                                                <ItemTemplate> 
                                                <asp:CheckBox ID="chkSeleccionaDGGRD" runat="server" AutoPostBack="true"/>  <%--OnCheckedChanged="chkSelecciona_CheckedChanged"--%>
                                               </ItemTemplate>                                                                   
                                            </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="R.D.I" ItemStyle-Width="10px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRDIGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "")%> '></asp:Label>                                                
                                            </ItemTemplate>                                                         
                                            <ItemStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="R.D.F" ItemStyle-Width="10px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRDFGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "")%> '></asp:Label>                                                
                                            </ItemTemplate>                                                         
                                            <ItemStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </fieldset>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>