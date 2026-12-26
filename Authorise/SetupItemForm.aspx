<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="SetupItemForm.aspx.cs" Inherits="Authorise_SetupItemForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style2
        {
        }
        .style3
        {
            width: 167px;
        }
        .style4
        {
            width: 28px;
        }
        .style6
       {
           width: 1px;
       }
       .style7
       {
           height: 7px;
       }
       .style8
       {
       }
       .style9
       {
           width: 221px;
       }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
<table class="style1" style="width: 100%">
    <tr>
        <td align="center" colspan="5" 
            
            style="font-size: medium; color: #800000; font-weight: bold; background-color: #FFCCFF; font-family: 'times New Roman', Times, serif;">
            Setup Item</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            <asp:Label ID="Label1" runat="server"></asp:Label>
        </td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            Item Type</td>
        <td>
            <asp:DropDownList ID="Droptype" runat="server" AutoPostBack="True" 
                onselectedindexchanged="Droptype_SelectedIndexChanged" Width="200px">
                <asp:ListItem></asp:ListItem>
                <asp:ListItem>YARN</asp:ListItem>
                <asp:ListItem>CHEMICALS</asp:ListItem>
                <asp:ListItem>DYES</asp:ListItem>
                <asp:ListItem>ACCESSORIES</asp:ListItem>
                <asp:ListItem>Machinery</asp:ListItem>
                <asp:ListItem>Electrical</asp:ListItem>
                <asp:ListItem>Spare Parts</asp:ListItem>
                <asp:ListItem>Sample</asp:ListItem>
                <asp:ListItem>GREY TOWEL</asp:ListItem>
            </asp:DropDownList>
        </td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            Item Name</td>
        <td>
            <asp:TextBox ID="TextBox2" runat="server" Width="200px"></asp:TextBox>
            <ajaxToolkit:AutoCompleteExtender ID="txtsuppliername_AutoCompleteExtender" runat="server" BehaviorID="txtsuppliername_AutoCompleteExtender" DelimiterCharacters="" ServicePath="" ServiceMethod="SearchItem" MinimumPrefixLength="1" TargetControlID="TextBox2">
            </ajaxToolkit:AutoCompleteExtender>
        </td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            Item Quantity</td>
        <td>
            <asp:TextBox ID="TextBox3" runat="server" Width="200px">0</asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            Price</td>
        <td>
            <asp:TextBox ID="TextBox4" runat="server" Width="200px">0</asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            Total</td>
        <td>
            <asp:TextBox ID="TextBox5" runat="server" Width="200px">0</asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            Unit</td>
        <td>
            <asp:DropDownList ID="DropDownList1"  runat="server" Width="200px">
               
            </asp:DropDownList>
           
        </td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            <asp:Button ID="Button1" runat="server" Text="Save" Width="66px" 
                onclick="Button1_Click" />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="Button2" runat="server" Text="Update" onclick="Button2_Click" />
        </td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td align="center" class="style2" colspan="5">
            <asp:GridView ID="GridView1" runat="server" Width="541px">
             <Columns>
                                <asp:TemplateField ControlStyle-BackColor="ActiveCaption" ControlStyle-ForeColor="Aqua" ControlStyle-Font-Bold="true" HeaderText="VIEW">
                                    <ItemTemplate>
                               <asp:CheckBox ID="CheckBox1" AutoPostBack="true" runat="server" 
                oncheckedchanged="CheckBox1_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                </Columns>
            </asp:GridView>       
        </td>
    </tr>
    <tr>
        <td class="style7" bgcolor="Maroon" colspan="5">
            </td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td style="font-weight: bold; font-size: medium; color: #800000">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
    <tr>
        <td align="center" class="style8" colspan="5">
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style9">
            &nbsp;</td>
        <td class="style3">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
    </tr>
</table></ContentTemplate></asp:UpdatePanel>
</asp:Content>

