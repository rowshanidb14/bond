<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="GRNInfoView_Form.aspx.cs" Inherits="Authorise_GRNInfoView_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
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
            GRN View Form</td>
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
        <td >
            &nbsp;</td>
        <td>
            File NO</td>
        <td class="style5">
            <asp:TextBox ID="txtfileno" runat="server" AutoPostBack="True"  Width="300px" Enabled="False"></asp:TextBox>
                </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            <asp:LinkButton ID="LinkBtnDelete" onclientclick="return confirm('Are you sure to Delete ? ');" runat="server" OnClick="LinkBtnDelete_Click">Delete</asp:LinkButton>
            </td>
    </tr>
        <tr>
            <td>&nbsp;</td>
            <td>Inv No</td>
            <td class="style5">
                <asp:TextBox ID="txtinvno" runat="server" Width="300px" Enabled="False"></asp:TextBox>
                
            </td>
            <td>&nbsp;</td>
            <td>Inv Date</td>
            <td>
                <asp:TextBox ID="txtinvdate" runat="server" Width="300px" Enabled="False"></asp:TextBox>
                <ajaxToolkit:CalendarExtender ID="txtinvdate_CalendarExtender" runat="server" BehaviorID="txtinvdate_CalendarExtender" TargetControlID="txtinvdate">
                </ajaxToolkit:CalendarExtender>
            </td>
        </tr>
        <tr>
        <td >
            </td>
        <td >
            CEPZ G_Pass</td>
        <td >
            <asp:TextBox ID="txtcepzgatepass" runat="server" Width="300px" Enabled="False"></asp:TextBox></td>
        <td >
            </td>
        <td >
            CEPZ G_Pass Date</td>
        <td ><asp:TextBox ID="txtcepzgatepassdate" runat="server" Width="300px" Enabled="False"></asp:TextBox>
            
            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" BehaviorID="txtcepzgatepassdate_CalendarExtender" TargetControlID="txtcepzgatepassdate">
            </ajaxToolkit:CalendarExtender>
            </td>
    </tr>
    
   
    <tr>
        <td >
            &nbsp;</td>
        <td>
            Supplier Name</td>
        <td >
            <asp:TextBox ID="txtsupplier" runat="server" Width="300px" Enabled="False"></asp:TextBox>
            <ajaxToolkit:AutoCompleteExtender ID="txtsup_AutoCompleteExtender" runat="server" ServiceMethod="Searcsupplier" 
                        MinimumPrefixLength="1" EnableCaching="false" CompletionInterval="100"
                      
                            CompletionSetCount="20" DelimiterCharacters="" Enabled="True" ServicePath="" TargetControlID="txtsupplier">
                        </ajaxToolkit:AutoCompleteExtender>
        </td>
        <td>
            &nbsp;</td>
        <td>
            C&amp;F Agent</td>
        <td>
            <asp:TextBox ID="txtagent" runat="server" Width="300px" Enabled="False"></asp:TextBox>
              <ajaxToolkit:AutoCompleteExtender ID="agentAutoCompleteExtender1" runat="server" ServiceMethod="Searcagent" 
                        MinimumPrefixLength="1" EnableCaching="false" CompletionInterval="100"
                            CompletionSetCount="2" DelimiterCharacters="" Enabled="True" ServicePath="" TargetControlID="txtagent">
                        </ajaxToolkit:AutoCompleteExtender>
        </td>
    </tr>
    

        <tr>
            <td>&nbsp;</td>
            <td>Remarks</td>
            <td><asp:TextBox ID="txtremarks" runat="server" Width="300px" Enabled="False"></asp:TextBox></td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="5"> 
                <asp:GridView ID="GridGrnView" runat="server" AutoGenerateColumns="false" Width="828px">
                <HeaderStyle BackColor="#003399" ForeColor="White" />
                    <Columns>
              
               <asp:BoundField DataField="GRNNo" HeaderText="GRNNo" />
               <asp:BoundField DataField="ItemName" HeaderText="ItemName" />
               <asp:BoundField DataField="GRNQty" HeaderText="GRNQty" />
               <asp:BoundField DataField="Price" HeaderText="Price" />
               <asp:BoundField DataField="Total" HeaderText="Total" />
               
           </Columns>
            </asp:GridView>
                &nbsp;</td>
        </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td >
            <asp:Label ID="lbltotal" runat="server"></asp:Label>
        </td>
        <td>
            &nbsp;</td>
        <td colspan="2">
            &nbsp;</td>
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
        <td align="center" class="style2" colspan="6">
            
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

