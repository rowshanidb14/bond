<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="ImportForm.aspx.cs" Inherits="Authorise_ImportForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .textboxstyle{
            width:300px;
        }
        .auto-style1 {
            height: 26px;
        }
    </style>
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>


    <table  style="width: 100%">
    <tr>
        <td align="center" 
            style="font-size: large; color: #FFFFFF; font-weight: bold; background-color: #663300; font-family: 'times New Roman', Times, serif;" 
              colspan="6">
            Import Materials Form</td>
    </tr>
    <tr>
        <td class="style7">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td >
            <asp:Label ID="lblsl" runat="server"></asp:Label>
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td  >
            &nbsp;</td>
        <td>
            File No</td>
        <td  >
            <asp:TextBox ID="txtfileno" runat="server" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Item Type</td>
        <td><asp:DropDownList ID="Dropitemtype" runat="server" AutoPostBack="True" 
                onselectedindexchanged="DropDownList4_SelectedIndexChanged" Width="300px">
                <asp:ListItem>YARN</asp:ListItem>
                <asp:ListItem>GREY TOWEL</asp:ListItem>
                <asp:ListItem>CHEMICALS</asp:ListItem>
                <asp:ListItem>DYES</asp:ListItem>
                <asp:ListItem>ACCESSORIES</asp:ListItem>
            </asp:DropDownList>
            </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            Bill Of Entry</td>
        <td class="style5">
            <asp:TextBox ID="txtbillofentry" runat="server" AutoPostBack="True" 
                ontextchanged="txtbillofentry_TextChanged" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Bill Entry Date</td>
        <td>
            <asp:TextBox ID="txtbillentrydate" runat="server" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="txtbillentrydate_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="txtbillentrydate">
            </asp:CalendarExtender>
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            IP No</td>
        <td >
            <asp:TextBox ID="txtipno" runat="server" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            IP Date</td>
        <td>
            <asp:TextBox ID="txtipdate" runat="server" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="txtipdate_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="txtipdate">
            </asp:CalendarExtender>
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            Bond No</td>
        <td >
            <asp:TextBox ID="txtbondno" runat="server" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Bond Date</td>
        <td>
            <asp:TextBox ID="txtbonddate" runat="server" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="txtbonddate_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="txtbonddate">
            </asp:CalendarExtender>
        </td>
    </tr>
    <tr>
        <td class="auto-style1" >
            </td>
        <td class="auto-style1">
            Inv No</td>
        <td class="auto-style1">
            <asp:TextBox ID="txtinvno" runat="server" Width="300px"></asp:TextBox>
        </td>
        <td class="auto-style1">
            </td>
        <td class="auto-style1">
            Inv Date</td>
        <td class="auto-style1">
            <asp:TextBox ID="txtinvdate" runat="server" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="txtinvdate_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="txtinvdate">
            </asp:CalendarExtender>
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            LC / Doc No</td>
        <td class="style5">
            <asp:TextBox ID="txtlcdocno" runat="server" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            LC / Doc Date</td>
        <td>
            <asp:TextBox ID="txtlcdocdate" runat="server" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="txtlcdocdate_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="txtlcdocdate">
            </asp:CalendarExtender>
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            Supplier Name</td>
        <td >
            <asp:TextBox ID="txtsupplier" runat="server" Width="300px"></asp:TextBox>
            <asp:AutoCompleteExtender ID="txtsup_AutoCompleteExtender" runat="server" ServiceMethod="Searcsupplier" 
                        MinimumPrefixLength="1" EnableCaching="false" CompletionInterval="100"
                      
                            CompletionSetCount="20" DelimiterCharacters="" Enabled="True" ServicePath="" TargetControlID="txtsupplier">
                        </asp:AutoCompleteExtender>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Agent</td>
        <td>
            <asp:TextBox ID="txtagent" runat="server" Width="300px"></asp:TextBox>
              <asp:AutoCompleteExtender ID="agentAutoCompleteExtender1" runat="server" ServiceMethod="Searcagent" 
                        MinimumPrefixLength="1" EnableCaching="false" CompletionInterval="100"
                            CompletionSetCount="2" DelimiterCharacters="" Enabled="True" ServicePath="" TargetControlID="txtagent">
                        </asp:AutoCompleteExtender>
        </td>
    </tr>
    <tr>
        <td >
            </td>
        <td >
            </td>
        <td >
            </td>
        <td >
            </td>
        <td >
            Material Type</td>
        <td >
            <asp:DropDownList ID="Droprcvtype" runat="server" Width="300px">
                <asp:ListItem>Import Materials</asp:ListItem>
                <asp:ListItem>Local Materials</asp:ListItem>
            </asp:DropDownList>
            </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td >
            <asp:Button ID="Button1" runat="server" Text="Step 1" onclick="Button1_Click" 
                Width="107px" />
        </td>
        <td>
            &nbsp;</td>
        <td colspan="2">
            <asp:Label ID="Label1" runat="server"></asp:Label>
            &nbsp;
            <asp:Label ID="Label3" runat="server" ForeColor="Red"></asp:Label>
            &nbsp;<asp:Label ID="Label5" runat="server" ForeColor="Red"></asp:Label>
            &nbsp;</td>
    </tr>
    <tr>
        <td  colspan="6" style="background-color: #800000">
            </td>
    </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td >
                <asp:Label ID="lblimpitemsl" runat="server"></asp:Label>
            </td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            Item Name</td>
        <td >
            <asp:TextBox ID="txtitemname" runat="server" AutoPostBack="True" 
                ontextchanged="txtitemname_TextChanged" Width="300px"></asp:TextBox>
            <asp:AutoCompleteExtender ID="txtitemname_AutoCompleteExtender" runat="server" 
                CompletionInterval="100" CompletionSetCount="2" DelimiterCharacters="" 
                EnableCaching="false" Enabled="True" MinimumPrefixLength="1" 
                ServiceMethod="SearchItem" TargetControlID="txtitemname">
            </asp:AutoCompleteExtender>
            <asp:Label ID="lblitemsl" runat="server"></asp:Label>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Quantity</td>
        <td>
            <asp:TextBox ID="txtqty" runat="server" AutoPostBack="True" 
                ontextchanged="txtqty_TextChanged" Width="300px"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            Price</td>
        <td class="style5">
            <asp:TextBox ID="txtprice" runat="server" Width="300px" AutoPostBack="True" 
                ontextchanged="txtprice_TextChanged"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Unit</td>
        <td>
            <asp:Label ID="lblunit" runat="server"></asp:Label></td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td >
            <asp:Label ID="Label4" runat="server" Font-Bold="False" Font-Size="Medium"></asp:Label>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Total</td>
        <td>
            <asp:TextBox ID="txttotal" runat="server" Enabled="False" Width="300px"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td >
            <asp:Button ID="Button2" runat="server" Text="Submit" Width="108px" 
                onclick="Button2_Click" />
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            <asp:Button ID="Button3" runat="server" onclick="Button3_Click" Text="Update" 
                Width="89px" />
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style5">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style8">
            </td>
        <td class="style9">
            File No</td>
        <td>
            <asp:TextBox ID="txtfilenosear" runat="server" Height="21px" Width="200px"></asp:TextBox>
            <asp:Button ID="Button4" runat="server" Height="23px" onclick="Button4_Click" 
                Text="Find" />
        </td>
        <td class="style9">
            </td>
        <td class="style9">
            </td>
        <td class="style9">
            </td>
    </tr>
    <tr>
        <td align="center" class="style2" colspan="6">
            <asp:GridView ID="GridView1" runat="server" Width="828px">
             <Columns>
                                <asp:TemplateField ControlStyle-BackColor="ActiveCaption" ControlStyle-ForeColor="Aqua" ControlStyle-Font-Bold="true" HeaderText="VIEW">
                                    <ItemTemplate>
                                      <asp:CheckBox ID="CheckBox1" AutoPostBack="true" runat="server" 
                oncheckedchanged="CheckBox1_CheckedChanged" />
                                    </ItemTemplate>
                                    <ControlStyle BackColor="ActiveCaption" Font-Bold="True" ForeColor="Aqua" />
                                </asp:TemplateField>

                                </Columns>
                <HeaderStyle BackColor="#003399" ForeColor="White" />
            </asp:GridView>
        </td>
    </tr>
    <tr>
        <td class="style7">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style5">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
</table></ContentTemplate></asp:UpdatePanel>
</asp:Content>

