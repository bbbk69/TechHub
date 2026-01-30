<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="AllProducts.aspx.cs" Inherits="Assignment.AllProducts" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="assets/css/AllProducts.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="py-5">
    <div class="container px-4 px-lg-5 mt-5">
        <h2 class="text-center mb-4">View All Products</h2>
        <div class="row">
            <!-- Filters Sidebar -->
            <div class="col-lg-3">
                <div class="filters-container">
                    <h4>Filters</h4>
                    <hr />
                    <!-- Brand Filter -->
                    <h5>Brand</h5>
                    <ul class="list-unstyled">
                        <li><input type="checkbox" id="brand1" /><label for="brand1"> Lenovo</label></li>
                        <li><input type="checkbox" id="brand2" /><label for="brand2"> MSI</label></li>
                        <li><input type="checkbox" id="brand3" /><label for="brand3"> Asus</label></li>
                    </ul>
                    <hr />
                    <!-- Price Filter -->
                    <h5>Price</h5>
                    <ul class="list-unstyled">
                        <li><input type="checkbox" id="price1" /><label for="price1"> Under $500</label></li>
                        <li><input type="checkbox" id="price2" /><label for="price2"> $500 - $1000</label></li>
                        <li><input type="checkbox" id="price3" /><label for="price3"> Above $1000</label></li>
                    </ul>
                    <hr />
                    <!-- Type Filter -->
                    <h5>Type</h5>
                    <ul class="list-unstyled">
                        <li><input type="checkbox" id="type1" /><label for="type1"> Laptop</label></li>
                        <li><input type="checkbox" id="type2" /><label for="type2"> Peripheral</label></li>
                    </ul>
                    <hr />
                    <!-- Availability Filter -->
                    <h5>Availability</h5>
                    <ul class="list-unstyled">
                        <li><input type="checkbox" id="available" /><label for="available"> In Stock</label></li>
                        <li><input type="checkbox" id="unavailable" /><label for="unavailable"> Out of Stock</label></li>
                    </ul>
                </div>
            </div>

            <!-- Product Cards -->
            <div class="col-lg-9">
                <!-- Laptop Category -->
                <div class="category mb-5">
                    <h4 class="mb-4">Laptops</h4>
                    <div class="row gx-4 gx-lg-5 row-cols-2 row-cols-md-3 row-cols-xl-4 justify-content-start">
                        <asp:Repeater ID="rptLaptops" runat="server">
                            <ItemTemplate>
                                <div class="col mb-5">
                                    <div class="card h-100">
                                        <!-- Clickable Image -->
                                        <asp:ImageButton 
                                            ID="imgLaptop" 
                                            runat="server" 
                                            ImageUrl='<%# Eval("images") %>' 
                                            AlternateText='<%# Eval("Name") %>' 
                                            PostBackUrl='<%# "ProductDetails.aspx?ProductID=" + Eval("ProductID") %>' 
                                            CssClass="card-img-top" />

                                        <div class="card-body p-4">
                                            <div class="text-left">
                                                <!-- Product Name -->
                                                <asp:Label ID="lblLaptopName" runat="server" Text='<%# Eval("Name") %>' CssClass="fw-bolder"></asp:Label>
                                                <br />
                                                <!-- Product Price -->
                                                <asp:Label ID="lblLaptopPrice" runat="server" Text='<%# "$" + Eval("Price") %>'  CssClass="fw-bolder card-price" ForeColor="red"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <!-- Peripheral Category -->
                <div class="category mb-5">
                    <h4 class="mb-4">Peripherals</h4>
                    <div class="row gx-4 gx-lg-5 row-cols-2 row-cols-md-3 row-cols-xl-4 justify-content-start">
                        <asp:Repeater ID="rptPeripherals" runat="server">
                            <ItemTemplate>
                                <div class="col mb-5">
                                    <div class="card h-100">
                                        <!-- Clickable Image -->
                                        <asp:ImageButton 
                                            ID="imgPeripheral" 
                                            runat="server" 
                                            ImageUrl='<%# Eval("Images") %>' 
                                            AlternateText='<%# Eval("Name") %>' 
                                            PostBackUrl='<%# "ProductDetails.aspx?ProductID=" + Eval("ProductID") %>' 
                                            CssClass="card-img-top" />

                                        <div class="card-body p-4">
                                            <div class="text-left">
                                                <!-- Product Name -->
                                                <asp:Label ID="lblPeripheralName" runat="server" Text='<%# Eval("Name") %>' CssClass="fw-bolder"></asp:Label>
                                                <br />
                                                <!-- Product Price -->
                                                <asp:Label ID="lblPeripheralPrice" runat="server" Text='<%# "$" + Eval("Price") %>'  CssClass="fw-bolder card-price" ForeColor="red"> </asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>
        </div>
    </div>
</section>
      
</asp:Content>
