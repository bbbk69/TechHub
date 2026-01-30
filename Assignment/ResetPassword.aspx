<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ResetPassword.aspx.cs" Inherits="Assignment.ResetPassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-6">
                <h2 class="mb-4">Reset Password</h2>

                <asp:Label ID="lblMessage" runat="server" CssClass="alert" Visible="false" />
                <br />

                <br />
                <div class="mb-3">
                    <asp:Label Text="New Password" AssociatedControlID="txtNewPassword" runat="server" />
                    <asp:TextBox ID="txtNewPassword" TextMode="Password" CssClass="form-control" runat="server" />
                    <asp:RequiredFieldValidator ControlToValidate="txtNewPassword" runat="server"
                        ErrorMessage="Required" CssClass="text-danger" />

                    <!-- Regular Expression Validator for Password Policy -->
                    <asp:RegularExpressionValidator
                        ID="revPassword"
                        runat="server"
                        ControlToValidate="txtNewPassword"
                        ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$"
                        ErrorMessage="Password must be at least 8 characters long, contain a number, an uppercase letter, a lowercase letter, and a special character."
                        ForeColor="Red"
                        Display="Dynamic" />
                </div>

                <div class="mb-3">
                    <asp:Label Text="Confirm Password" AssociatedControlID="txtConfirmPassword" runat="server" />
                    <asp:TextBox ID="txtConfirmPassword" TextMode="Password" CssClass="form-control" runat="server" />
                    <asp:CompareValidator ControlToValidate="txtConfirmPassword" ControlToCompare="txtNewPassword"
                        runat="server" ErrorMessage="Passwords must match" CssClass="text-danger" />
                </div>

                <asp:Button ID="btnReset" Text="Reset Password" CssClass="btn btn-primary"
                    OnClick="btnReset_Click" runat="server" />
            </div>
        </div>
    </div>
</asp:Content>
