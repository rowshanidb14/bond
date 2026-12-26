<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="AmendmentInfo_Form.aspx.cs" Inherits="Authorise_AmendmentInfo_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
     <style type="text/css">
        .modal
{
    position: fixed;
    z-index: 999;
    height: 100%;
    width: 100%;
    top: 0;
    background-color: rgba(0,0,0,0.4);

}
.center
{
    z-index: 1000;
    margin: 300px auto;
    padding: 10px;
    width: 130px;
    background-color: White;
    border-radius: 10px;
    background-color: rgba(0,0,0,0.4);
    -moz-opacity: 1;
}
.center img
{
    height: 128px;
    width: 128px;
}
    .modalPopup
    {
        background-color: #FFFFFF;
        width: 800px;
        border: 3px solid #0DA9D0;
        height:450px;
        position:inherit;
    }
    .modalPopup .header
    {
        background-color: #2FBDF1;
        height: 30px;
        color: White;
        line-height: 30px;
        text-align: center;
        font-weight: bold;
    }

    .modalPopup .footer
    {
        padding: 3px;
    }
    .modalPopup .button
    {
        height: 23px;
        color: White;
        line-height: 23px;
        text-align: center;
        font-weight: bold;
        cursor: pointer;
        background-color: Red;
        border: 1px solid #5C5C5C;
    }

        </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>


    <table  style="width: 100%">
    <tr>
        <td align="center" 
            style="font-size: large; color: #FFFFFF; font-weight: bold; background-color: #663300; font-family: 'times New Roman', Times, serif;" 
              colspan="6">
            Amendment Info Form</td>
    </tr>
    <tr>
        <td class="style7">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td >
            
            &nbsp;</td>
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
            <asp:Label ID="lbllcid" runat="server" Font-Size="X-Small"></asp:Label>
        </td>
        <td class="style5" colspan="4">
            <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal" Width="518px" AutoPostBack="True" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged">
                <asp:ListItem Selected="True">Time Extension</asp:ListItem>
                <asp:ListItem>Quantity Increase</asp:ListItem>
                <asp:ListItem>Price Increase</asp:ListItem>
                <asp:ListItem>Others</asp:ListItem>
            </asp:RadioButtonList>
        </td>
    </tr>
        <tr>
            <td>&nbsp;</td>
            <td>LC / Doc No</td>
            <td class="style5">
                <asp:TextBox ID="txtlcdocno" runat="server" AutoPostBack="True" OnTextChanged="txtlcdocno_TextChanged" Width="300px"></asp:TextBox>
                <ajaxToolkit:AutoCompleteExtender ID="txtlcdocno_AutoCompleteExtender" runat="server" BehaviorID="txtlcdocno_AutoCompleteExtender" DelimiterCharacters="" MinimumPrefixLength="1" ServiceMethod="SearcLC" ServicePath="" TargetControlID="txtlcdocno">
                </ajaxToolkit:AutoCompleteExtender>
            </td>
            <td>&nbsp;</td>
            <td>LC / Doc Date</td>
            <td>
                <asp:Label ID="lbllcdate" runat="server" Text=""></asp:Label>
            </td>
        </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            Supplier Name</td>
        <td class="style5">
            <asp:Label ID="lblsuppliername" runat="server" Text=""></asp:Label></td>
        <td>
            &nbsp;</td>
        <td>
            Expiry Date</td>
        <td>
            <asp:Label ID="lblexpirydate" runat="server" Text=""></asp:Label></td>
    </tr>
   
        <tr>
            <td>&nbsp;</td>
            <td>Amendment No</td>
            <td>
            <asp:TextBox ID="txtamendno" runat="server" Width="300px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
            <td>Last LC Ship Date</td>
            <td>
                <asp:Label ID="lbllclastshipdate" runat="server"></asp:Label>
            </td>
        </tr>

        <tr>
            <td>&nbsp;</td>
            <td>Description</td>
            <td><asp:TextBox ID="txtamenddescrip" runat="server" Width="300px"></asp:TextBox></td>
            <td>&nbsp;</td>
            <td>Last Ship Date</td>
            <td><asp:TextBox ID="txtlastshipdate" runat="server" Width="300px"></asp:TextBox>
            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" 
                Enabled="True" TargetControlID="txtlastshipdate">
            </ajaxToolkit:CalendarExtender></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>Remarks</td>
            <td><asp:TextBox ID="txtremarks" runat="server" Width="300px"></asp:TextBox></td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="5" align="center">
                
                <asp:GridView ID="GridLcItemView" AutoGenerateColumns="false" runat="server" Width="905px">
            <HeaderStyle BackColor="#003399" ForeColor="White" />
           <Columns>
               <asp:TemplateField>
                   <HeaderTemplate>
                       <asp:CheckBox ID="chkselectall" AutoPostBack="true" runat="server" OnCheckedChanged="chkselectall_CheckedChanged" />
                   </HeaderTemplate>
                   <ItemTemplate>
                       <asp:CheckBox ID="chkselect"  runat="server" />
                   </ItemTemplate>
               </asp:TemplateField>
                <asp:TemplateField  HeaderText="Item Name">
                   
                   <ItemTemplate>
                       <asp:TextBox ID="txtitemname" Enabled="false" Text='<%# Bind("ItemName") %>' Width="200px" runat="server"></asp:TextBox>
                   </ItemTemplate>
                    </asp:TemplateField>
               <asp:BoundField DataField="Unit" HeaderText="Unit" />
               <asp:BoundField DataField="PreLCQty" HeaderText="PreLCQty" />
                <asp:TemplateField HeaderText="LCQuantity">
                   <ItemTemplate>
                       <asp:Label ID="lblpreinvqty" runat="server" Text='<%# Bind("LCQuantity") %>'></asp:Label>
                   </ItemTemplate>
                    </asp:TemplateField>
               <asp:BoundField DataField="AmendQty" HeaderText="AmendQty" />
                  <asp:TemplateField HeaderText="Quantity">
                   <ItemTemplate>
                       <asp:TextBox ID="txtQty" Width="80px" runat="server" Text="0"></asp:TextBox>
                   </ItemTemplate>
                    </asp:TemplateField>
               <asp:BoundField DataField="Price" HeaderText="Price" />
               <asp:TemplateField HeaderText="Price">
                   <ItemTemplate>
                       <asp:TextBox ID="txtprice" Width="80px" runat="server" Text='<%# Bind("Price") %>'></asp:TextBox>
                   </ItemTemplate>
                    </asp:TemplateField>
               <asp:BoundField DataField="LCItemSL" HeaderText="LCItemSL" />
                <asp:TemplateField  HeaderText="MSG">
                   <ItemTemplate>
                       <asp:LinkButton ID="linkbtnmsg" runat="server"></asp:LinkButton>
                   </ItemTemplate>
                    </asp:TemplateField>
           </Columns>
        </asp:GridView>
                
            </td>
        </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td colspan="4" >
            <asp:Button ID="Button1" runat="server" Text="Submit Amendment" onclick="Button1_Click" 
                Width="166px" Font-Bold="True" Height="29px" />
            &nbsp; <asp:Label ID="lbltotal" runat="server"></asp:Label></td>
    </tr>
    <tr>
        <td  colspan="6" style="background-color: #800000">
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
            LC No</td>
        <td>
            <asp:TextBox ID="txtfilenosear" runat="server" Height="21px" Width="200px"></asp:TextBox>
            <asp:Button ID="Button4" runat="server" Height="27px" onclick="Button4_Click" 
                Text="Find" Width="47px" />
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
            <div style="overflow:scroll; width:920px;">
            <asp:GridView ID="GridAmendView" runat="server" Width="828px">
            
                <HeaderStyle BackColor="#003399" ForeColor="White" />
            </asp:GridView>
                </div>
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
</table>
            </ContentTemplate>
         </asp:UpdatePanel>
</asp:Content>

