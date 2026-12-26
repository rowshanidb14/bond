<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="Certificate.aspx.cs" Inherits="Authorise_Certificate" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
    .style2
    {
        height: 125px;
    }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>
    
     <asp:UpdatePanel ID="UpdatePanel1" runat="server">

        <ContentTemplate>
    <table class="style1">
    <tr>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td align="right">
            Invoice NO&nbsp;&nbsp;&nbsp;
        </td>
        <td>
&nbsp;
            <asp:TextBox ID="txtinvno" runat="server" Height="22px" Width="300px"></asp:TextBox>
             <asp:AutoCompleteExtender ID="txtinvno_AutoCompleteExtender" runat="server" ServiceMethod="Searchinv" 
                        MinimumPrefixLength="1" EnableCaching="false" CompletionInterval="100"
                            CompletionSetCount="2" DelimiterCharacters="" Enabled="True" ServicePath="" TargetControlID="txtinvno">
                        </asp:AutoCompleteExtender>
&nbsp;<asp:Button ID="Button1" runat="server" onclick="Button1_Click" Text="Load" />
        </td>
    </tr>
    <tr>
        <td align="center" class="style2" colspan="2">
            <asp:GridView ID="GridView1" runat="server">
                <HeaderStyle BackColor="#003399" ForeColor="White" />
            </asp:GridView>
        </td>
    </tr>
    <tr>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;&nbsp;<asp:Button ID="Button2" runat="server" onclick="Button2_Click" 
                Text="Move to Bond" Width="117px" 
                onclientclick="return confirm('Are you sure to Move ? ');" />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="Button3" runat="server" BorderColor="Red" Font-Bold="True" 
                onclick="Button3_Click" 
                onclientclick="return confirm('Are you sure to Delete ? ');" Text="Delete" 
                Width="65px" />
        </td>
    </tr>
</table>
</ContentTemplate></asp:UpdatePanel>

</asp:Content>

