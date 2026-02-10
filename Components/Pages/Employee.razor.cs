using BHSNCJW.BO;
using BPASPTemplateNC8V2.BO;
using bplib;
using Microsoft.AspNetCore.Components;
using Syncfusion.Blazor.Grids;
using Syncfusion.Blazor.Inputs;
using System.Data;
using static System.Net.WebRequestMethods;

namespace BPASPTemplateNC8V2.Components.Pages
{
    public partial class Employee
    {
        #region Inject Services
        // 1. Navigate Manager to redirect to specific page
        [Inject] NavigationManager _navigationManager { get; set; }
        // 2. Global State which store global state varibales
        [Inject] myGlobal myGlobalInstance { get; set; }
        #endregion

        #region Variables
        // Variables to store constant value
        private const string MODULE_NAME = "EMPLOYEE";

        // Variables to handle UI component visibilty 
        private bool isHiddenAddOrEditEmployeeForm = true;
        private bool isHiddenSearchAndEditTab = true;

        private bool isVisibleDialogBox = false;
        private bool isVisibleConfirmationBtn = false;

        // Variables to store element text
        public string btnCreateOrSaveEmployee = "";
        public string btnCancelAddOrSaveEmployee = "Cancel";

        private string dialogHeader = "";
        private string dialogBody = "";
        private string btnMessageOk = "OK";

        // Variables to store css class name
        private string dialogHeaderClass = "";

        // Varibales to handle add or edit employee
        private modEmployee employeeEntity = new modEmployee();
        private List<modEmployee> employeeList = new List<modEmployee>();
        #endregion

        #region Initialized Method
        // Function that runs when page is loaded first
        protected override void OnInitialized()
        {
            // Check if user is logged in or not
            if (myGlobalInstance.CUR_LOGIN_STATE != "2")
            {
                _navigationManager.NavigateTo("loginPage");
                return;
            }
        }
        #endregion

        #region Event Handler Functions
        // Function to handle cross(X) button click
        public void closeTab()
        {
            _navigationManager.NavigateTo("home");
        }

        // Function to handle add/edit button click
        public void DivClick(string divName)
        {
            if (divName.Trim().ToUpper() == "DATAENTRY")
            {
                isHiddenAddOrEditEmployeeForm = false;
                isHiddenSearchAndEditTab = true;
                AddEmployee();
            }
            else if (divName.Trim().ToUpper() == "SEARCHTAB")
            {
                isHiddenAddOrEditEmployeeForm = true;
                isHiddenSearchAndEditTab = false;
                employeeList.Clear();
            }
        }

        // Function to handle add employee button click
        public void btnSaveEmployee_Click()
        {
            if (CheckAccess(MODULE_NAME + ".EDIT") == false)
            {
                return;
            }
            SaveEmployeeToTable();
        }

        // Function to handle cancel button click
        public void btnCancelEmployee_Click()
        {
            if (btnCreateOrSaveEmployee.ToUpper() == "SAVE")
            {
                employeeEntity = new modEmployee();
                DivClick("SEARCHTAB");
            }
            else
            {
                employeeEntity = new modEmployee();
                isHiddenAddOrEditEmployeeForm = true;
            }
        }
        // Function to handle close dialog button
        public void CloseDialog_Click()
        {
            this.isVisibleDialogBox = false;
        }
        // Function to handle file upload
        public async Task OnFileUpload(UploadChangeEventArgs args)
        {
            Console.WriteLine("UPLOAD FIRED");

            foreach (var file in args.Files)
            {
                var stream = file.File.OpenReadStream(long.MaxValue);

                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);

                employeeEntity.EmpPic = ms.ToArray();

                Console.WriteLine("UPLOAD SIZE: " + employeeEntity.EmpPic?.Length);
            }
        }
        #endregion

        #region UI Rendering Functions
        // Function to add employee init
        private void AddEmployee()
        {
            clsGenID objGenID = new clsGenID();
            string strEntryID = "";

            try
            {
                employeeEntity = new modEmployee();

                objGenID = new clsGenID();
                objGenID.GenID(DateTime.Now.ToShortDateString().ToString(), "EMPLOYEE", out strEntryID);
                employeeEntity.sysId = "EMP-" + strEntryID;

                btnCreateOrSaveEmployee = "Create";
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Function to render dialog box
        private void ShowDialog(string MesageText, string MessateType)
        {
            this.isVisibleDialogBox = true;
            this.isVisibleConfirmationBtn = true;

            if (MessateType.ToUpper() == "OK")
            {
                this.dialogHeader = "OK";
                this.dialogBody = MesageText;
                dialogHeaderClass = "ok-header";
            }
            if (MessateType.ToUpper() == "ERROR")
            {
                this.dialogHeader = "ERROR";
                this.dialogBody = MesageText;
                dialogHeaderClass = "error-header";
            }
            if (MessateType.ToUpper() == "DELETE")
            {
                if (CheckAccess(MODULE_NAME + ".DELETE") == false)
                {
                    return;
                }
                this.isVisibleConfirmationBtn = false;
                this.btnMessageOk = "No";
                this.dialogHeader = "Confirmation";
                this.dialogBody = MesageText;
                dialogHeaderClass = "confirmation-header";
            }
        }
        #endregion

        #region Database CRUD Operational Functions
        // Function to save employee entity into the table in database
        private void SaveEmployeeToTable()
        {
            System.Data.DataSet dsLocal;
            System.Data.DataTable dtLocal;
            System.Data.DataRow drLocal;
            System.Data.DataView dvLocal;
            clsEmployee dbOpObj;
            bool DATA_OK = false;
            string strMsg = "";

            // Validation
            if (string.IsNullOrEmpty(employeeEntity.empName))
                strMsg += "Employee name should not be blank\n";

            if (employeeEntity.salary <= 0)
                strMsg += "Employee salary should not be blank\n";

            if (!employeeEntity.doj.HasValue)
                strMsg += "Employee date of joining should not be blank\n";

            if (string.IsNullOrEmpty(employeeEntity.department))
                strMsg += "Employee department should not be null\n";

            DATA_OK = string.IsNullOrEmpty(strMsg);

            if (!DATA_OK)
            {
                ShowDialog("Error Message:\n" + strMsg, "ERROR");
                return;
            }
            dbOpObj = new clsEmployee();
            dsLocal = dbOpObj.GetEmployeeData();

            dtLocal = dsLocal.Tables[0];
            dvLocal = new DataView(dtLocal);

            // Check existing record
            dvLocal.RowFilter = $"empName = '{employeeEntity.empName}' AND department = '{employeeEntity.department}'";

            if (dvLocal.Count == 0)
            { // New
                drLocal = dtLocal.NewRow();
                UpdateTheDataRowEmployee("ADDNEW", ref drLocal);
                dtLocal.Rows.Add(drLocal);
            }
            else
            { // Edit
                drLocal = dvLocal[0].Row;
                drLocal.BeginEdit();
                UpdateTheDataRowEmployee("EDIT", ref drLocal);
                drLocal.EndEdit();
            }

            dvLocal.RowFilter = null;
            dbOpObj.SaveData(dsLocal);

            btnCancelEmployee_Click();
            ShowDialog("Data saved successfully...", "OK");
        }

        #endregion

        #region Helper Functions
        // Function to check user authorities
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
        }
        private void UpdateTheDataRowEmployee(string OPN_FLAG, ref System.Data.DataRow drLocal)
        {
            try
            {
                if (OPN_FLAG == "ADDNEW")
                {
                    drLocal["sysId"] = clsWebLib.RetValidLen(employeeEntity.sysId, 200);
                }
                drLocal["doj"] = employeeEntity.doj;
                drLocal["EmpPic"] = employeeEntity.EmpPic != null ? (object)employeeEntity.EmpPic : DBNull.Value;
                drLocal["department"] = employeeEntity.department;
                drLocal["empName"] = employeeEntity.empName;
                drLocal["salary"] = employeeEntity.salary;

                Console.WriteLine("SAVE SIZE: " + employeeEntity.EmpPic?.Length);

            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
