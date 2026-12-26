<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="ExportDocBackForm.aspx.cs" Inherits="Authorise_ExportDocBackForm" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
.btncolor:hover 
{
    color:Aqua;
    background-color: Purple;
}
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>
    

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">

        <ContentTemplate>
       
<table class="style1" style="width: 100%">
    <tr>
        <td align="center" colspan="5" 
            
            style="font-size: medium; color: #800000; font-weight: bold; background-color: #FFCCFF; font-family: 'times New Roman', Times, serif;">
            Export Info return from CNF</td>
    </tr>
    <tr>
        <td>
            &nbsp;</td>
        <td colspan="4">
        &nbsp;</td>
    </tr>
    <tr>
        <td>Invoice NO</td>
        <td colspan="4">
            <asp:TextBox ID="txtinvno" runat="server" AutoPostBack="True" ontextchanged="txtinvno_TextChanged" Width="300px"></asp:TextBox>
            <asp:AutoCompleteExtender ID="txtinvno_AutoCompleteExtender" runat="server" CompletionInterval="100" CompletionSetCount="2" DelimiterCharacters="" EnableCaching="false" Enabled="True" MinimumPrefixLength="1" ServiceMethod="Searchinv" ServicePath="" TargetControlID="txtinvno">
            </asp:AutoCompleteExtender>
            &nbsp;<asp:Button ID="btnpre" runat="server" CssClass="btncolor" Font-Bold="True" onclick="btnpre_Click" Text="&lt;&lt;" />
            <asp:Button ID="Button1" runat="server" CssClass="btncolor" Font-Bold="True" onclick="Button1_Click" Text="&gt;&gt;" />
            &nbsp;<asp:Label ID="lbldocsl" runat="server"></asp:Label>
            &nbsp;&nbsp;
            <asp:Label ID="lblinvdate" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td>
            Exp NO</td>
        <td>
            <asp:TextBox ID="txtexpno" runat="server" Width="300px"></asp:TextBox>
            <asp:AutoCompleteExtender ID="txtexpno_AutoCompleteExtender" runat="server" ServiceMethod="Searchexp" 
                        MinimumPrefixLength="1" EnableCaching="false" CompletionInterval="100"
                            CompletionSetCount="2"
                DelimiterCharacters="" Enabled="True" ServicePath="" TargetControlID="txtexpno">
            </asp:AutoCompleteExtender>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Exp Date</td>
        <td>
            <asp:TextBox ID="txtexpdate" runat="server" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="txtexpdate_CalendarExtender" runat="server"
                Enabled="True" TargetControlID="txtexpdate">
            </asp:CalendarExtender>
        </td>
    </tr>
    <tr>
        <td>
            EP NO</td>
        <td>
            <asp:TextBox ID="txtepno" runat="server" Width="300px"></asp:TextBox>
            <asp:AutoCompleteExtender ID="txtepno_AutoCompleteExtender" runat="server" ServiceMethod="Searchep" 
                        MinimumPrefixLength="1" EnableCaching="false" CompletionInterval="100"
                            CompletionSetCount="2"
                DelimiterCharacters="" Enabled="True" ServicePath="" TargetControlID="txtepno">
            </asp:AutoCompleteExtender>
        </td>
        <td>
            &nbsp;</td>
        <td>
            EP Date</td>
        <td>
            <asp:TextBox ID="txtepdate" runat="server" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="txtepdate_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="txtepdate">
            </asp:CalendarExtender>
        </td>
    </tr>
    <tr>
        <td>
            Ship Bill NO</td>
        <td>
            <asp:TextBox ID="txtshipbillno" runat="server" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Ship Bill Date</td>
        <td>
            <asp:TextBox ID="txtshipbilldate" runat="server" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="txtshipbilldate_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="txtshipbilldate">
            </asp:CalendarExtender>
        </td>
    </tr>
    <tr>
        <td>
            Realized Amount ($)</td>
        <td>
            <asp:TextBox ID="txtrealizedamt" runat="server" Width="300px">0</asp:TextBox>
            <br />
        </td>
        <td>
            &nbsp;</td>
        <td>
            Agent</td>
        <td>
            <asp:DropDownList ID="DropDownList1" runat="server" 
                DataSourceID="SqlDataSource1" DataTextField="AgentName" 
                DataValueField="AgentName" Width="300px">
            </asp:DropDownList>
            <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                ConnectionString="<%$ ConnectionStrings:BondDBConnectionString %>" 
                SelectCommand="SELECT [AgentName] FROM [AgentInfoTab]"></asp:SqlDataSource>
            <asp:LinkButton ID="LinkButton5" runat="server" 
                onclientclick="window.open('SetupAgent.aspx','_blank')">PUT</asp:LinkButton>
        </td>
    </tr>
    <tr>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td align="center" colspan="5">                 
            
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False">
            <Columns>
                        <asp:TemplateField>
                        <HeaderTemplate>
                                      <asp:CheckBox ID="chkSelectAll" runat="server" Checked="true"/>
                                    </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chb1" runat="server" Checked="True" />
                            </ItemTemplate>
                        </asp:TemplateField>
                       
                         <asp:TemplateField HeaderText="ItemName">
                                    <ItemTemplate>
                         <asp:Label ID="lbliname" runat="server" Text='<%# Bind("ItemName") %>'></asp:Label>  
             
                                    </ItemTemplate>
                                </asp:TemplateField>
                         <asp:BoundField DataField="UsePercent" HeaderText="Use %" />
                        <asp:BoundField DataField="UseQty" HeaderText="Use Qty" />
                        <asp:BoundField DataField="WastagePercent" HeaderText="Wast%" />
                        <asp:BoundField DataField="WastageQty" HeaderText="Wast Qty" />
                         <asp:BoundField DataField="TotalUPQty" HeaderText="TotalQty" />
                        <asp:BoundField DataField="TakenQty" HeaderText="TakenQty" />
                        <asp:BoundField DataField="OpeningQty" HeaderText="OpeningQty" />
                        <asp:BoundField DataField="OpeningVal" HeaderText="OpeningVal" />
                        <asp:BoundField DataField="ClosingQty" HeaderText="ClosingQty" />
                        <asp:BoundField DataField="ClosingVal" HeaderText="ClosingVal" />
                        <asp:BoundField DataField="expmetSL" HeaderText="MetSL" />
                       
                    </Columns>
                <HeaderStyle BackColor="#003399" ForeColor="White" />
            </asp:GridView>  
        </td>
    </tr>
    <tr>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td>
            &nbsp;</td>
        <td>
            <asp:Button ID="Button2" runat="server" onclick="Button2_Click" Text="Save" 
                Width="87px" />
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td>
            &nbsp;</td>
        <td>
            
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td align="center" colspan="5" style="text-align: left">
            &nbsp;</td>
    </tr>
    <tr>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
</table>
</ContentTemplate></asp:UpdatePanel>
</asp:Content>

