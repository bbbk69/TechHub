<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="UserProfile.aspx.cs" Inherits="Assignment.UserProfile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="assets/css/UserProfile.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="profile-container">
        <!-- Sidebar -->
        <div class="sidebar">
            <asp:Button ID="btnProfile" runat="server" Text="My Profile" 
                CssClass="sidebar-button active" OnClick="SwitchView" CommandArgument="0" />
            
            <asp:Button ID="btnAddress" runat="server" Text="Delivery Address" 
                CssClass="sidebar-button" OnClick="SwitchView" CommandArgument="1" />
            
            <asp:Button ID="btnOrders" runat="server" Text="My Orders" 
                CssClass="sidebar-button" OnClick="SwitchView" CommandArgument="2" />
            
            <asp:Button ID="btnPassword" runat="server" Text="Change Password" 
                CssClass="sidebar-button" OnClick="SwitchView" CommandArgument="3" />
        </div>

        <!-- Content Area -->
        <div class="content-area">
            <!-- Profile View -->
            <asp:Panel ID="pnlProfile" runat="server" CssClass="view-container active">
                <h2>My Profile</h2>
                <div class="profile-form">
                    <div class="form-group">
                        <label>First Name</label>
                        <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control"/>
                    </div>
                    <div class="form-group">
                        <label>Last Name</label>
                        <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control"/>
                    </div>
                    <div class="form-group">
                        <label>Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-control"/>
                    </div>
                    <div class="form-group">
                        <label>Contact</label>
                        <asp:TextBox ID="txtContact" runat="server" TextMode="Number" CssClass="form-control" />
                    </div>
                    <asp:Button ID="btnUpdate" runat="server" Text="Update Profile" 
                        CssClass="btn btn-primary" OnClick="btnUpdate_Click" />
                    <asp:Label ID="lblMessage" runat="server" CssClass="text-success" />
                </div>
            </asp:Panel>

            <!-- Address View -->
            <asp:Panel ID="pnlAddress" runat="server" CssClass="view-container">
                <h2>Delivery Address</h2>
                <div class="form-group">
                    <label>Street Address</label>
                    <asp:TextBox ID="txtStreet" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group">
                    <label>City</label>
                    <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group">
                    <label>Postal Code</label>
                    <asp:TextBox ID="txtPostalCode" runat="server" CssClass="form-control" />
                </div>
                <asp:Button ID="btnSaveAddress" runat="server" Text="Save Address" 
                    CssClass="btn btn-primary"/>
            </asp:Panel>

            <!-- Orders View -->
            <asp:Panel ID="pnlOrders" runat="server" CssClass="view-container">
                <h2>Order History</h2>
                <asp:Repeater ID="rptOrders" runat="server">
                    <HeaderTemplate>
                        <table class="table">
                            <thead>
                                <tr>
                                    <th>Order Date</th>
                                    <th>Total Amount</th>                                
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("OrderDate", "{0:yyyy-MM-dd}") %></td>
                            <td>$<%# Eval("TotalAmount") %></td>
         
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </tbody>
            </table>
       
                    </FooterTemplate>
                </asp:Repeater>
            </asp:Panel>


            <!-- Change Password View -->
            <asp:Panel ID="pnlPassword" runat="server" CssClass="view-container">
                <h2>Change Password</h2>
                <div class="form-group">
                    <label>New Password</label>
                    <asp:TextBox ID="txtNewPassword" runat="server" Placeholder="NewPassword" TextMode="Password" CssClass="form-control" />
                </div>

                <asp:RegularExpressionValidator
                    ID="RegularExpressionValidator1"
                    runat="server" ControlToValidate="txtConfirmPassword"
                    ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$"
                    ErrorMessage="Password must be at least 8 characters long, contain a number, an uppercase letter, a lowercase letter, and a special character."
                    ForeColor="Red" Display="Dynamic">
                </asp:RegularExpressionValidator>

                <div class="form-group">
                    <label>Confirm Password</label>
                    <asp:TextBox ID="txtConfirmPassword" runat="server" Placeholder="Confirm Password" TextMode="Password" CssClass="form-control" />
                </div>
              
                <asp:CompareValidator ID="CompareValidatorPW" runat="server"
                    ErrorMessage="Passwords must match" ControlToCompare="txtNewPassword"
                    ControlToValidate="txtConfirmPassword" ForeColor="Red">
                </asp:CompareValidator>
                <br />

                <asp:Button ID="btnChangePassword" runat="server" Text="Change Password"  CssClass="btn btn-primary" onclick="btnChangePassword_Click"/>
                <asp:Label ID="lblPasswordMessage" runat="server" CssClass="text-success" />

               
            </asp:Panel>
        </div>
    </div>
</asp:Content>
