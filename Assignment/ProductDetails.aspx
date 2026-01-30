<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ProductDetails.aspx.cs" Inherits="Assignment.ProductDetails" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="assets/css/ProductDetails.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css">

    <style>
        .Star {
            background-image: url(images/Star.gif);
            height: 17px;
            width: 17px;
        }

        .WaitingStar {
            background-image: url(images/WaitingStar.gif);
            height: 17px;
            width: 17px;
        }

        .FilledStar {
            background-image: url(images/FilledStar.gif);
            height: 17px;
            width: 17px;
        }
   </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container py-5">
        <div class="row">
            <!-- Product Image -->
            <div class="col-md-6">
                <asp:Image ID="imgProduct" runat="server" CssClass="product-image img-fluid rounded" />
            </div>

            <!-- Product Details -->
            <div class="col-md-6">
                <div class="product-name">
                    <asp:Label ID="lblprodName" runat="server" Text="Label"></asp:Label>
                </div>

                <div class="product-price">
                    <asp:Label ID="lblprodPrice" runat="server" Text="Label"></asp:Label>
                </div>


                <div class="product-description mt-4">
                    <asp:Label ID="lblprodDescription" runat="server" Text="Label"></asp:Label>
                </div>

                <div class="product-quantity mt-4">
                    <h5>Quantity</h5>
                    <div class="input-group" style="max-width: 200px;">
                        <!-- Decrease Quantity Button -->
                       <!-- Decrease Quantity Button -->
                        <asp:Button ID="btnDecrease" runat="server" Text="-" CssClass="btn btn-outline-secondary" OnClick="btnDecrease_Click" />

                        <!-- Quantity TextBox -->
                        <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control text-center" Text="1" ReadOnly="true" Width="60px" />

                        <!-- Increase Quantity Button -->
                        <asp:Button ID="Button1" runat="server" Text="+" CssClass="btn btn-outline-secondary" OnClick="btnIncrease_Click" />
                    </div>
                </div>

                <div class="mt-4">
                    <asp:Button ID="btnAddToCart" runat="server" Text="Add to Cart" onclick="btnAddToCart_Click" CssClass="btn btn-success btn-lg product-details-btn product-details-btn-lg" />
                </div>
            </div>
        </div>
    </div>

    <div class="rating-container">

        <div class="prodName">
            <asp:Label ID="Label2" runat="server" Text="Customer Review"></asp:Label>
        </div>

        <div class="rating-containers">
            <div class="leftratings">
                <asp:Label ID="Label1" runat="server" Text="Average Rating" CssClass="rating-heading"></asp:Label><br />
                <asp:Label ID="lblavgrating" runat="server" Text="Label"></asp:Label>

                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                <asp:Rating ID="Rating1" runat="server"
                    StarCssClass="far fa-star"
                    WaitingStarCssClass="fas fa-star-half-alt"
                    EmptyStarCssClass="far fa-star"
                    FilledStarCssClass="fas fa-star"
                    RatingAlign="Horizontal"
                    RatingDirection="LeftToRightTopToBottom">
                </asp:Rating>
                <br />
            </div>
            <asp:Label ID="lblresult" runat="server" Text="" Font-Size="Smaller"></asp:Label>
        </div>

        <div class="rightratings">
            <asp:TextBox runat="server" ID="txtreview" TextMode="MultiLine" CssClass="review-input"></asp:TextBox>
            <asp:Button runat="server" Text="Submit Review" ID="btnSubmit" CssClass="submit-review-btn" OnClick="btnSubmit_Click" />
        </div>

    </div>
</asp:Content>
