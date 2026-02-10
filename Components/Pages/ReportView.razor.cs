using BHSNCJW.BO;
using BPASPTemplateNC8V2.BO;
using bplib;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;
using Microsoft.JSInterop;
using Syncfusion.Blazor.PivotView;
using Syncfusion.XlsIO;

namespace BPASPTemplateNC8V2.Components.Pages
{
    public partial class ReportView
    {
        [Inject]
        Microsoft.JSInterop.IJSRuntime JS { get; set; }
        [Inject]
        IConfiguration _Configuration { get; set; }
        [Inject] 
        NavigationManager _navigationManager { get; set; }
        [Inject]
        myGlobal myGlobalInstance { get; set; }
        private string MODULENAME = "";        

        private bool IsVisibleDialog { get; set; } = false;
        private bool IsVisibleConfirmationBtn { get; set; } = true;
        private string DialogHeader = "";
        private string DialogBody = "";
        string DialogHeaderClass = "";
        string DeleteMsgFlag = "";
        string btnMessageOk = "OK";

        private modExcelInput excelInput = new modExcelInput();

        #region Form Load

        #endregion

        #region Message or Dialog Box
        private void ShowDialog(string MesageText, string MessateType)
        {
            this.IsVisibleDialog = true;
            this.IsVisibleConfirmationBtn = true;

            if (MessateType.ToUpper() == "OK")
            {
                this.DialogHeader = "OK";
                this.DialogBody = MesageText;
                DialogHeaderClass = "ok-header";
            }
            if (MessateType.ToUpper() == "ERROR")
            {
                this.DialogHeader = "ERROR";
                this.DialogBody = MesageText;
                DialogHeaderClass = "error-header";
            }
            if (MessateType.ToUpper() == "DELETE")
            {
                if (CheckAccess(MODULENAME + ".DELETE") == false)
                {
                    return;
                }
                this.IsVisibleConfirmationBtn = false;
                this.btnMessageOk = "No";
                this.DialogHeader = "Confirmation";
                this.DialogBody = MesageText;
                DialogHeaderClass = "confirmation-header";
            }
        }
        private void CloseDialog()
        {
            this.IsVisibleDialog = false;
        }//eof
        private void DeleteData_Click()
        {
            clsApplication objApp = new clsApplication();

            try
            {
                //objApp.DeleteFMFixedEntity(modEntityFixed.EntityType, modEntityFixed.Code);
                //this.IsVisibleDialog = false;

                //DivClick("SearchTab");
                //LoadSearchData(false, modddlEntityType.EntityType);
                //StateHasChanged();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }//eof
        #endregion

        #region Data Entry Event
        public void btnClose_Click()
        {
            _navigationManager.NavigateTo("home");
        }
        public void btnDownloadExcel_Click()
        {
            try
            {
                CreateDailyExpense_Xls();
            }
            catch (Exception ex)
            {
                ShowDialog(ex.Message, "ERROR");
            }

        }
        public void btnDownloadExcelWWWroot_Click()
        {
            try
            {
                CreateDailyExpenseWWWRoot_Xls();
            }
            catch (Exception ex)
            {
                ShowDialog(ex.Message, "ERROR");
            }
            
        }
        public void btnDownloadExcelProjectFolder_Click()
        {
            try
            {
                CreateDailyExpenseInProjectFolder_Xls();
            }
            catch (Exception ex)
            {
                ShowDialog(ex.Message, "ERROR");
            }

        }
        #endregion

        #region Data Entry Funtion
        public void CreateDailyExpense_Xls()
        {
            IApplication application = null;
            IWorkbook workbook = null;
            string ViewHeader = "Daily Expense Date between :" + excelInput.fromDate + " - " + excelInput.toDate;
            string excelFileName = "DailyExp.xlsx";
            clsRepo clsRepo = new clsRepo();

            try
            {
                // Step 1 : Instantiate the spreadsheet creation engine.
                using (ExcelEngine excelEngine = new ExcelEngine())
                {
                    // Step 2 : Instantiate the excel application object.
                    application = excelEngine.Excel;
                    workbook = application.Workbooks.Create(1);
                    IWorksheet sheet = workbook.Worksheets[0];
                    sheet.Name = "DailyExp";
                    sheet.IsGridLinesVisible = false;
                    workbook.Version = ExcelVersion.Excel2016;

                    // Fill data in the worksheet
                    clsRepo.DailyExpenseStatusDataXls_Admin(myGlobalInstance.CUR_SITEID, ViewHeader, ref sheet);

                    // Save the workbook to a MemoryStream
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        workbook.SaveAs(memoryStream);
                        memoryStream.Position = 0;

                        // Convert the MemoryStream to base64 string
                        byte[] fileBytes = memoryStream.ToArray();
                        string base64String = Convert.ToBase64String(fileBytes);

                        // Call JS to trigger file download from base64
                        JS.InvokeVoidAsync("downloadFileFromBase64", base64String, excelFileName);
                    }
                }
            }
            catch (System.IO.IOException iex)
            {
                throw (iex);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                // Close the workbook and release resources
                workbook?.Close();
                application = null;
            }
        }
        public void CreateDailyExpenseWWWRoot_Xls()
        {
            IApplication application = null;
            IWorkbook workbook = null;
            string ViewHeader = "Daily Expense Date between :"+ excelInput.fromDate + " - " + excelInput.toDate;
            string excelFileName = "DailyExp.xlsx";
            System.IO.FileInfo myFile = null;
            clsRepo clsRepo = new clsRepo();
            string filePath = _Configuration["PathToReportFolder:ReportFileRootPath"] + "/" + excelFileName;

            try
            {
                // Writer 	
                myFile = new System.IO.FileInfo(excelFileName);
                if (myFile.Exists == true)
                {
                    myFile.Delete();
                }

                //Step 1 : Instantiate the spreadsheet creation engine.
                using (ExcelEngine excelEngine = new ExcelEngine())
                {
                    //Step 2 : Instantiate the excel application object.
                    application = excelEngine.Excel;
                    //The new workbook Creating with 1 worksheets
                    workbook = application.Workbooks.Create(1);
                    //The first worksheet object in the worksheets collection is accessed.
                    IWorksheet sheet = workbook.Worksheets[0];
                    sheet.Name = "DailyExp";
                    //Grid Line False
                    sheet.IsGridLinesVisible = false;
                    workbook.Version = ExcelVersion.Excel2016;

                    clsRepo.DailyExpenseStatusDataXls_Admin(myGlobalInstance.CUR_SITEID, ViewHeader, ref sheet);

                    //Write the MemoryStream to a file on disk
                    using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    {
                        //Save the created Excel document to MemoryStream
                        workbook.SaveAs(fileStream);
                    }

                    // You can display a message or redirect to the saved file
                    _navigationManager.NavigateTo($"OutputRootFile/{excelFileName}", forceLoad: true);                    
                }
            }
            catch (System.IO.IOException iex)
            {
                throw (iex);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                //No exception will be thrown if there are unsaved workbooks.
                workbook.Close();
                //excelEngine.ThrowNotSavedOnDestroy = false;
                application = null;
                //excelEngine.Dispose();
                myFile = null;
            }
        }//EOF
        public void CreateDailyExpenseInProjectFolder_Xls()
        {
            IApplication application = null;
            IWorkbook workbook = null;
            string ViewHeader = "Daily Expense Date between :" + excelInput.fromDate + " - " + excelInput.toDate;
            string excelFileName = "DailyExp.xlsx";
            System.IO.FileInfo myFile = null;
            clsRepo clsRepo = new clsRepo();
            string filePath = _Configuration["PathToReportFolder:ReportFilePath"] + "/" + excelFileName;

            try
            {
                // Writer 
                myFile = new System.IO.FileInfo(filePath);
                if (myFile.Exists)
                {
                    myFile.Delete();
                }

                // Step 1 : Instantiate the spreadsheet creation engine.
                using (ExcelEngine excelEngine = new ExcelEngine())
                {
                    // Step 2 : Instantiate the excel application object.
                    application = excelEngine.Excel;
                    workbook = application.Workbooks.Create(1);
                    IWorksheet sheet = workbook.Worksheets[0];
                    sheet.Name = "DailyExp";
                    sheet.IsGridLinesVisible = false;
                    workbook.Version = ExcelVersion.Excel2016;

                    // Fill data in the worksheet
                    clsRepo.DailyExpenseStatusDataXls_Admin(myGlobalInstance.CUR_SITEID, ViewHeader, ref sheet);

                    // Save the Excel file to the specified path using a FileStream
                    using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    {
                        workbook.SaveAs(fileStream);
                    }

                    if (System.IO.File.Exists(filePath))
                    {
                        // Read the file and convert it to a base64 string
                        byte[] fileBytes = System.IO.File.ReadAllBytesAsync(filePath).Result;
                        string base64String = Convert.ToBase64String(fileBytes);

                        // Call JS to trigger file download
                        JS.InvokeVoidAsync("downloadFileFromBase64", base64String, excelFileName);
                    }
                }
            }
            catch (System.IO.IOException iex)
            {
                throw (iex);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                // Close the workbook and release resources
                workbook?.Close();
                application = null;
                myFile = null;
            }
        }       

        #endregion

        #region Common Funtion
        private bool CheckAccess(string ModuleName)
        {
            string strMessage = "";

            clsWebUISecurityControl.CheckUserAccess(myGlobalInstance.CUR_USER_ID, ModuleName.ToUpper(), ref strMessage);
            if (strMessage.Length > 0)
            {
                ShowDialog(strMessage, "ERROR");
                return false;
            }
            else
            {
                return true;
            }
        }//eof

        #endregion
    }
}
