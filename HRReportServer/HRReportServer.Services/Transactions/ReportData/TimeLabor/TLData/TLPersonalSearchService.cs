
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView.Request;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HRReportServer.Services.Transactions.ReportData.TimeLabor.TLData;

public class TLPersonalSearchService : ITLPersonalSearchService
{
    public async Task<Document> TLPersonalSearchExportPdfAsync(DailyWorkTimeFileRequestDTO workTimeReqDTO)
    {
        var data = workTimeReqDTO.DocumentFiles;
        var firstData = data.FirstOrDefault();

        var tldate = data.Where(x => x.Shift_Name != "Total");
        var startDate = tldate.Min(obj => obj.Tl_Date);
        var endDate = tldate.Max(obj => obj.Tl_Date);

        Document document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4); //page.Margin(1, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.MarginVertical(10);
                page.MarginLeft(9);
                page.MarginRight(10);
                page.DefaultTextStyle(x => x.FontSize(7).FontFamily("Calibri"));

                page.Header()
                    .Height(50)
                    .Column(column =>
                {
                    column.Item()
                        .Row(row =>
                    {
                        row.RelativeItem()
                            .AlignCenter()
                            .Text("TIME & LABOR PERSONAL INFORMATION")
                            .SemiBold()
                            .FontSize(11);
                    });

                    column.Item()
                        .PaddingTop(10)
                        .Row(row =>
                    {
                        row.RelativeItem()
                            .AlignLeft()
                            .Text($"NIK & Name : {firstData.Name} ({firstData.EmpNo})");

                        row.RelativeItem()
                            .AlignRight()
                            .Text($"Job Position : {firstData.Job_Post_Nm}");
                    });

                    column.Item()
                        .PaddingTop(1)
                        .Row(row =>
                    {
                        row.RelativeItem()
                            .AlignLeft()
                            .Text($"Organization : {firstData.Org_Nm}");

                        row.RelativeItem()
                            .AlignRight()
                            .Text($"Period : {startDate.ToString("yyyy-MM-dd")} - {endDate.ToString("yyyy-MM-dd")}");
                    });
                });

                page.Content()
                    .Table(table =>
                {
                    // Define columns
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(40); // Date
                        columns.RelativeColumn(2);  // Shift Name
                        columns.ConstantColumn(40);  // Work Status
                        columns.ConstantColumn(45); // Begin Time
                        columns.ConstantColumn(45); // End Time
                        columns.ConstantColumn(28); // Work Time
                        columns.ConstantColumn(28); // OT
                        columns.ConstantColumn(28); // 150 %
                        columns.ConstantColumn(28); // 200 %
                        columns.ConstantColumn(28); // 300 %
                        columns.ConstantColumn(28); // 400 %
                        columns.ConstantColumn(45); // Early
                        columns.ConstantColumn(45); // Late
                    });

                    // Header row
                    int paddHeadv = 5;
                    int paddHeadh = 3;
                    table.Header(header =>
                    {
                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("Date")
                            .Bold();

                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("Shift Name")
                            .Bold();

                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("Work Status")
                            .Bold();

                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("Begin Time")
                            .Bold();

                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("End Time")
                            .Bold();

                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("Work Time")
                            .Bold();

                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("Over Time")
                            .Bold();

                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("150 %")
                            .Bold();

                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("200 %")
                            .Bold();

                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("300 %")
                            .Bold();

                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("400 %")
                            .Bold();

                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("Early")
                            .Bold();

                        header.Cell().Border(1)
                            .BorderColor(Color.FromRGB(156, 171, 153))
                            .Background(Color.FromRGB(223, 231, 222))
                            .PaddingVertical(paddHeadv)
                            .PaddingHorizontal(paddHeadh)
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("Late")
                            .Bold();
                    });

                    // Detail row
                    foreach (var item in data)
                    {
                        string tlDate = item.Tl_Date.ToString() == "0001/01/01 00:00:00" ? "" : item.Tl_Date.ToString("yyyy-MM-dd");
                        table.Cell().Element(CellStyle).AlignCenter().Text(tlDate);
                        table.Cell().Element(CellStyle).AlignLeft().Text(item.Shift_Name);
                        table.Cell().Element(CellStyle).AlignLeft().Text(item.Work_Status_Nm);
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.Begin_Time);
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.End_Time);
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.Week_Base.ToString());
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.Week_OT.ToString());
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.Nor_OT_15.ToString());
                        table.Cell().Element(CellStyle).AlignCenter().Text((item.Nor_OT_20 + (item.Hol_OT_20 ?? 0)).ToString());
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.Hol_OT_30.ToString());
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.Hol_OT_40.ToString());
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.Early_Time);
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.Late_Time);

                        static IContainer CellStyle(IContainer container)
                        {
                            return container.Border(1)
                                .BorderColor(Color.FromRGB(156, 171, 153))
                                .PaddingVertical(5)
                                .PaddingHorizontal(3);
                        }
                    }
                });
            });
        });

        return document;
    }
}