<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="Assignment.Cart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="assets/css/cart.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container py-5">
        <h2>Cart</h2>
        <asp:Label ID="lblCartMessage" runat="server" Text="Your cart is empty." Visible="false" CssClass="text-muted"> </asp:Label>

        <!-- Repeater to display cart items -->
        <asp:Repeater ID="rptCart" runat="server" OnItemCommand="rptCart_ItemCommand" OnItemDataBound="rptCart_ItemDataBound">
            <HeaderTemplate>
                <div class="cart-header row">
                    <div class="col-md-6"><strong>Product</strong></div>
                    <div class="col-md-2"><strong>Price</strong></div>
                    <div class="col-md-2"><strong>Quantity</strong></div>
                    <div class="col-md-2"><strong>Total</strong></div>
                </div>
            </HeaderTemplate>
            <ItemTemplate>
                <div class="cart-item row mb-3">
                    <div class="col-md-6">
                        <img src='<%# Eval("ImageUrl") %>' alt='<%# Eval("ProductName") %>' class="img-thumbnail" style="max-width: 100px;" />
                        <span><%# Eval("ProductName") %></span>
                    </div>
                    <div class="col-md-2">
                        $<%# Eval("Price", "{0:F2}") %>
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtQuantity" runat="server" Text='<%# Eval("Quantity") %>' CssClass="form-control" Width="60px" />
                        <asp:Button ID="btnUpdate" runat="server" Text="Update" CommandName="Update" CommandArgument='<%# Eval("ProductID") %>' CssClass="btn btn-sm btn-secondary mt-2" />
                    </div>
                    <div class="col-md-2">
                        $<%# Eval("TotalPrice", "{0:F2}") %>
                    </div>
                    <div class="col-md-12 text-right">
                        <asp:Button ID="btnRemove" runat="server" Text="Remove" CommandName="Remove" CommandArgument='<%# Eval("ProductID") %>' CssClass="btn btn-sm btn-danger" />
                    </div>
                    <asp:HiddenField ID="hfTotalPrice" runat="server" Value='<%# Eval("TotalPrice") %>' />
                </div>
            </ItemTemplate>
            <FooterTemplate>
                <div class="cart-footer row">
                    <div class="col-md-12 text-right">
                        <strong>Grand Total: $<asp:Literal ID="litGrandTotal" runat="server" /></strong>
                    </div>
                </div>
            </FooterTemplate>
        </asp:Repeater>

        <!-- Checkout Button -->
        <div class="text-right mt-4">
            <asp:Button ID="btnCheckout" runat="server" Text="Proceed to Checkout" CssClass="btn btn-primary btn-lg" OnClick="btnCheckout_Click" />
        </div>
    </div>
</asp:Content>
