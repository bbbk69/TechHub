<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Admin-Chart.aspx.cs" Inherits="Assignment.Admin_Chart" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .chart-container {
    background: #f8f9fa; /* Light gray background */
    padding: 20px;
    border-radius: 10px;
    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1); /* Soft shadow */
    text-align: center;
    max-width: 650px;
    margin: 20px auto;
}

.chart-container .aspChart {
    border-radius: 8px;
}

.chart-container .legend {
    font-weight: bold;
    color: #333;
}

.chart-container .axis-title {
    font-weight: bold;
    color: #444;
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  <div class="chart-container">
        <asp:Chart ID="salesChart" runat="server" Width="600" Height="400">
            <ChartAreas>
                <asp:ChartArea Name="ChartArea1" BackColor="white" BorderColor="black" BorderWidth="2">
                    <AxisX Title="Product ID" TitleFont="Arial, 10, style=bold" />
                    <AxisY Title="Total Sales in SGD" TitleFont="Arial, 10, style=bold" />
                </asp:ChartArea>
            </ChartAreas>
            <Legends>
                <asp:Legend Name="Legend1" Docking="Top" />
            </Legends>
            <Series>
                <asp:Series Name="Sales" ChartType="Column" XValueMember="ProductID" YValueMembers="TotalSales" Color="royalblue" BorderColor="black" BorderWidth="2" />
            </Series>
        </asp:Chart>
    </div>
</asp:Content>
