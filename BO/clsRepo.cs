using BHSNCJW.BO;
using Syncfusion.Drawing;
using Syncfusion.XlsIO;
using System.ComponentModel.DataAnnotations;

namespace BPASPTemplateNC8V2.BO
{
    public class clsRepo
    {
        #region [R01] - Daily Expense Status.XLSX

        public void DailyExpenseStatusDataXls_Admin(string SITEID, string strHeader, ref Syncfusion.XlsIO.IWorksheet sheet)
        {
            System.Data.DataSet dsLocal = null;
            string hex01 = "#FFDDEBF7";
            string hex02 = "#ffe699";
            string hex03 = "#e6ff99";
            string hex04 = "#99e6ff";
            string hex05 = "#99ffb3";

            System.Drawing.Color LightBlue_Color = System.Drawing.ColorTranslator.FromHtml(hex01);
            System.Drawing.Color Color02 = System.Drawing.ColorTranslator.FromHtml(hex02);
            System.Drawing.Color Color03 = System.Drawing.ColorTranslator.FromHtml(hex03);
            System.Drawing.Color Color04 = System.Drawing.ColorTranslator.FromHtml(hex04);
            System.Drawing.Color Color05 = System.Drawing.ColorTranslator.FromHtml(hex05);

            int ROW = 1;
            int i = 0;
            string strCardNumber = "";
            clsApplication clsApp = null;

            try
            {

                #region Report Titel

                sheet.Range["A1:D2"].CellStyle.Font.FontName = "Consolas";
                sheet.Range["A1:D2"].CellStyle.Font.Size = 12f;
                sheet.Range["A1:D2"].CellStyle.Font.Bold = true;
                sheet.Range["A1:D2"].RowHeight = 20;
                sheet.Range["A1:D2"].HorizontalAlignment = ExcelHAlign.HAlignCenter;
                sheet.Range["A1:D2"].VerticalAlignment = ExcelVAlign.VAlignTop;
                sheet.Range["A1:D1"].CellStyle.Color = Color.LightYellow;
                sheet.Range["A1:D1"].RowHeight = 15;
                sheet.Range["A1:D1"].Merge();
                sheet.Range["A1"].Text = strHeader;

                #endregion

                sheet.Range["A4"].FreezePanes();

                ROW = 2;

                clsApp = new clsApplication();
                clsApp.GetDailyExpAll(SITEID, "", out dsLocal);

                if (dsLocal.Tables[0].Rows.Count > 0)
                {
                    #region Details Heading

                    sheet.Range["A" + ROW + ":D" + ROW].HorizontalAlignment = ExcelHAlign.HAlignLeft;
                    sheet.Range["A" + ROW + ":D" + ROW].VerticalAlignment = ExcelVAlign.VAlignCenter;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Font.FontName = "Consolas";
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Font.Bold = true;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Font.Size = 9f;
                    sheet.Range["A" + ROW + ":D" + ROW].WrapText = true;
                    sheet.Range["A" + ROW + ":D" + ROW].RowHeight = 15;

                    ROW = ROW + 1;
                    sheet.Range["A" + ROW + ":D" + ROW].HorizontalAlignment = ExcelHAlign.HAlignCenter;
                    sheet.Range["A" + ROW + ":D" + ROW].VerticalAlignment = ExcelVAlign.VAlignCenter;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Font.FontName = "Consolas";
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Font.Bold = true;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Font.Size = 9f;
                    sheet.Range["A" + ROW + ":D" + ROW].WrapText = true;
                    sheet.Range["A" + ROW + ":D" + ROW].RowHeight = 29;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Borders.LineStyle = ExcelLineStyle.Thin;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Borders[ExcelBordersIndex.DiagonalDown].ShowDiagonalLine = false;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Borders[ExcelBordersIndex.DiagonalUp].ShowDiagonalLine = false;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Interior.Color = Color.LightBlue;
                    sheet.Range["A" + ROW + ":D" + ROW].VerticalAlignment = ExcelVAlign.VAlignTop;

                    sheet.Range["A" + ROW].Text = "User Account";
                    sheet.Range["A" + ROW].ColumnWidth = 12;
                    sheet.Range["B" + ROW].Text = "Account Code";
                    sheet.Range["B" + ROW].ColumnWidth = 12;
                    sheet.Range["C" + ROW].Text = "Pay By";
                    sheet.Range["C" + ROW].ColumnWidth = 12;
                    sheet.Range["D" + ROW].Text = "EntryDate";
                    sheet.Range["D" + ROW].ColumnWidth = 14;

                    #endregion

                    ROW++;

                    i = 0;

                    while (i < dsLocal.Tables[0].Rows.Count)
                    {

                        sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Font.FontName = "Consolas";
                        sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Font.Size = 10f;
                        sheet.Range["A" + ROW + ":D" + ROW].WrapText = true;
                        sheet.Range["A" + ROW + ":D" + ROW].RowHeight = 13;
                        sheet.Range["A" + ROW + ":D" + ROW].HorizontalAlignment = ExcelHAlign.HAlignLeft;
                        sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Borders.LineStyle = ExcelLineStyle.Hair;
                        sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Borders[ExcelBordersIndex.DiagonalDown].ShowDiagonalLine = false;
                        sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Borders[ExcelBordersIndex.DiagonalUp].ShowDiagonalLine = false;


                        sheet["A" + ROW].Text = dsLocal.Tables[0].Rows[i]["userAc"].ToString();
                        sheet["B" + ROW].Text = dsLocal.Tables[0].Rows[i]["actCode"].ToString();
                        sheet["D" + ROW].Text = bplib.clsWebLib.makeBaseBlank(bplib.clsWebLib.DateData_DBToApp(dsLocal.Tables[0].Rows[i]["EntryDate"].ToString(), bplib.clsWebLib.DB_DATE_FORMAT).ToString("dd-MMM-yyyy"));
                        sheet["C" + ROW].Text = dsLocal.Tables[0].Rows[i]["payBy"].ToString();

                        strCardNumber = "";
                        i++;
                        ROW++;
                    }
                }
                else
                {
                    sheet.Range["A" + ROW + ":D" + ROW].Text = "No Data Available................";
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Font.FontName = "Tahoma";
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Font.Size = 8f;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Font.Bold = true;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Font.Color = Syncfusion.XlsIO.ExcelKnownColors.White;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Interior.Color = Color.Red;
                    sheet.Range["A" + ROW + ":D" + ROW].Merge();
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Borders.LineStyle = ExcelLineStyle.Thin;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Borders[ExcelBordersIndex.DiagonalDown].ShowDiagonalLine = false;
                    sheet.Range["A" + ROW + ":D" + ROW].CellStyle.Borders[ExcelBordersIndex.DiagonalUp].ShowDiagonalLine = false;
                    //ROW++;
                }

                //Setting Page format - Actual page set to be used to all reports must 
                sheet.PageSetup.TopMargin = .17;
                sheet.PageSetup.BottomMargin = .24;
                sheet.PageSetup.FooterMargin = .17;
                sheet.PageSetup.LeftFooter = "&\"Times New Roman\"&06" + "Printing Date : " + System.DateTime.Now.ToString("dd-MMM-yyyy");
                sheet.PageSetup.RightFooter = "&\"Times New Roman\"&06" + "Page &P of &N";
                sheet.PageSetup.LeftMargin = .17;
                sheet.PageSetup.RightMargin = .17;
                sheet.PageSetup.Orientation = ExcelPageOrientation.Landscape;
                sheet.PageSetup.FitToPagesTall = 0;
                sheet.PageSetup.FitToPagesWide = 1;
                sheet.PageSetup.PrintTitleRows = "$1:$1";
                //---------------------------
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                dsLocal = null;
            }
        }//EOF

        #endregion
    }
}
