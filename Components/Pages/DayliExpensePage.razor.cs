using BHSNCJW.BO;
using BPASPTemplateNC8V2.BO;
using bplib;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
using Syncfusion.Blazor.Grids;
using System.Data;

namespace BPASPTemplateNC8V2.Components.Pages
{
    public partial class DayliExpensePage    {
        [Inject] 
        NavigationManager _navigationManager { get; set; }
        [Inject]
        myGlobal myGlobalInstance { get; set; }

        private bool? canceledMessageBox;
        private string MODULENAME = "DAILY_EXPENSE";       
        private bool DataEntry = true;
        private bool SearchTab = true;

        private bool IsVisibleDialog { get; set; } = false;
        private bool IsVisibleConfirmationBtn { get; set; } = true;
        private string DialogHeader = "";
        private string DialogBody = "";
        string DialogHeaderClass = "";
        string DeleteMsgFlag = "";
        string btnMessageOk = "OK";

        private modSearchModel modSearch = new modSearchModel();
        private List<modSearchModel> searchList = new List<modSearchModel>();
        private modSearchddlModel modddlSearch = new modSearchddlModel();
        private List<string> ddlsearchList = new List<string>();

        private modUpdateDailyExp modDailyExp = new modUpdateDailyExp();
        private List<modUpdateDailyExp> modDailyExpList = new List<modUpdateDailyExp>();        
        IQueryable<modUpdateDailyExp> DailyExpQueryable = null;
        private List<modAccountCode> ddlAccCodeList = new List<modAccountCode>();
        private modAccountCode modAccCode = new modAccountCode();
        private List<modUserAccount> ddluserAccList = new List<modUserAccount>();       
        string ExpCount = "";
        private string btnSaveDailyExp = "";
        private string btnCancelDailyExp = "Cancel";
        private bool hideDeleteDailyExp = true;

        #region Initialization
        protected override void OnInitialized()
        {
            if (myGlobalInstance.CUR_LOGIN_STATE != "2")
            {
                _navigationManager.NavigateTo("loginPage");
            }

            LoadDynamicData();
        }
        #endregion

        #region Dialog Box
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
                objApp.DeleteDailyExp(modDailyExp.expId, myGlobalInstance.CUR_SITEID);
                this.IsVisibleDialog = false;

                DivClick("SearchTab");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }//eof
        #endregion

        #region Tab Management
        private void DivClick(string tab)
        {
            DataEntry = true;
            SearchTab = true;

            if (tab.ToUpper() == "DATAENTRY")
            {
                DataEntry = false;
                AddNewExpense();
            }
            if (tab.ToUpper() == "SEARCHTAB")
            {
                SearchTab = false;
                LoadSearchData(true, "");
            }
        }
        #endregion

        #region Data Entry Event
        public void btnClose_Click()
        {
            _navigationManager.NavigateTo("home");
        }        
        public void btnSearch_Click()
        {
            clsApplication clsApp = new clsApplication();
            DataSet dsLocal = null;
            string stringKey = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(modSearch.Value))
                {
                    if (!string.IsNullOrEmpty(modSearch.SearchByValue))
                    {
                        stringKey = modSearch.SearchByValue.Trim() + " like '%" + modSearch.Value.Trim() + "%'";

                        LoadSearchData(true, stringKey);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDialog(ex.Message, "ERROR");
            }
        }
        public void btnCancelSearch_Click()
        {
            modSearch = new modSearchModel();
        }

        public void btnSaveDailyExp_Click()
        {
            if (CheckAccess(MODULENAME + ".EDIT") == false)
            {
                return;
            }
            SaveDailyExp();
        }
        public void btnCancelDailyExp_Click()
        {
            if(btnSaveDailyExp.ToUpper() == "SAVE")
            {
                modDailyExp = new modUpdateDailyExp();
                DivClick("SEARCHTAB");
            }
            else
            {
                modDailyExp = new modUpdateDailyExp();
                //AddNewExpense();
            }           
        }
        public void OnEmployee_CommandClick(CommandClickEventArgs<modUpdateDailyExp> args)
        {
            try
            {
                if (args.CommandColumn.ButtonOption.Content.ToString().ToUpper() == "EDIT")
                {                   
                    DivClick("DATAENTRY");
                    modDailyExp = args.RowData;
                    //btnSaveDailyExp = "Save";
                    hideDeleteDailyExp = false;
                }
                if (args.CommandColumn.ButtonOption.Content.ToString().ToUpper() == "DELETE")
                {
                    modDailyExp = args.RowData;
                    if (CheckAccess(MODULENAME + ".DELETE") == false)
                    {
                        return;
                    }
                    ShowDialog("Do you want to delete this data???", "DELETE");
                }
            }
            catch (Exception ex)
            {
                ShowDialog(ex.Message, "ERROR");
            }
        } // eof
        #endregion

        #region Data Entry Function
        private void LoadSearchData(bool IsLoadData, string Key)
        {
            DataSet dsLocal = null;
            DataTable dtLocal = null;
            clsApplication clsApp = null;
            modDailyExpList = new List<modUpdateDailyExp>();

            try
            {
                clsApp = new clsApplication();
                clsApp.GetDailyExpAll(myGlobalInstance.CUR_SITEID, Key, out dsLocal);

                if (IsLoadData)
                {
                    if (dsLocal.Tables[0].Rows.Count > 0)
                    {
                        ExpCount = "Daily Expense List count : " + dsLocal.Tables[0].Rows.Count;
                        string strDsValue = JsonConvert.SerializeObject(dsLocal.Tables[0]);
                        modDailyExpList = JsonConvert.DeserializeObject<List<modUpdateDailyExp>>(strDsValue)!;
                    }
                    else
                    {
                        ExpCount = "Daily Expense List count : 0";
                    }
                    DailyExpQueryable = modDailyExpList.AsQueryable();

                    ddlsearchList = GetDropdownValue(dsLocal);
                }
            }
            catch (Exception ex)
            {
                ShowDialog(ex.Message, "ERROR");
            }
        }//EOF
        private List<string> GetDropdownValue(DataSet dsLocal)
        {
            DataTable dtLocal = null;
            List<string> ColName = new List<string>();

            try
            {
                if (dsLocal.Tables[0].Columns.Count > 0)
                {
                    dtLocal = dsLocal.Tables[0];

                    GetTableDefination(ref dtLocal);

                    if (dtLocal.Columns.Count > 0)
                    {
                        foreach (var columnName in dtLocal.Columns)
                        {
                            ColName.Add(columnName.ToString()!.ToUpper());
                        }
                    }
                }
                return ColName;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private DataTable GetTableDefination(ref DataTable dtFind)
        {

            DataTable dt = new DataTable("tblSearchKeyList");
            dt.Columns.Add("EntryID", typeof(String));

            for (Int32 i = 0; i < dtFind.Columns.Count; i++)
            {
                if (dtFind.Columns[i].DataType == typeof(System.String) ||
                    dtFind.Columns[i].DataType == typeof(System.Char))
                {
                    if (dtFind.Columns[i].ColumnName.ToString().Length >= 4)
                    {
                        if (dtFind.Columns[i].ColumnName.ToString().Substring(dtFind.Columns[i].ColumnName.ToString().Length - 4, 4).ToUpper() == "DATE")
                        {//do nothing
                        }
                        else
                        {
                            dt.Rows.Add(new Object[] { dtFind.Columns[i].ColumnName.ToString() });
                        }
                    }
                    else
                    {
                        dt.Rows.Add(new Object[] { dtFind.Columns[i].ColumnName.ToString() });
                    }
                }
            }
            dt.AcceptChanges();
            return dt;
        } // End Function
        private void LoadDynamicData()
        {
            DataSet dsLocal = null;
            DataTable dtLocal = null;
            clsApplication clsApp = null;

            try
            {
                clsApp = new clsApplication();

                //User Account
                clsApp.GetUserBySITEID(myGlobalInstance.CUR_SITEID, out dsLocal);
                if (dsLocal.Tables[0].Rows.Count > 0)
                {                   
                    string strDsValue = JsonConvert.SerializeObject(dsLocal.Tables[0]);
                    ddluserAccList = JsonConvert.DeserializeObject<List<modUserAccount>>(strDsValue)!;                 
                }

                //Account Code
                clsApp.GetAccCodeBySITEID(myGlobalInstance.CUR_SITEID, out dsLocal);
                if (dsLocal.Tables[0].Rows.Count > 0)
                {
                    string strDsValue = JsonConvert.SerializeObject(dsLocal.Tables[0]);
                    ddlAccCodeList = JsonConvert.DeserializeObject<List<modAccountCode>>(strDsValue)!;
                }
            }
            catch (Exception ex)
            {
                ShowDialog(ex.Message, "ERROR");
            }
        }//EOF
        public void AddNewExpense()
        {
            clsGenID objGenID = new clsGenID();
            string strEntryID = "";

            try
            {
                modDailyExp = new modUpdateDailyExp();

                objGenID = new clsGenID();
                objGenID.GenID(DateTime.Now.ToShortDateString().ToString(), "DAILY_EXP", out strEntryID);
                modDailyExp.expId = "E-" + strEntryID;
                modDailyExp.SiteId = myGlobalInstance.CUR_SITEID.Trim();

                btnSaveDailyExp = "Create";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SaveDailyExp()
        {
            System.Data.DataSet dsLocalIncome = null;
            System.Data.DataSet dsLocal = null;
            System.Data.DataTable dtLocal = null;
            System.Data.DataRow drLocal = null;
            System.Data.DataView dvLocal = null;
            clsApplication objApp = null;
            bool DATA_OK = false;
            string strMsg = "";

            try
            {
                objApp = new clsApplication();

                if (DATA_OK == false)
                {
                    if (string.IsNullOrEmpty(modDailyExp.actCode))
                    {
                        Exception ex = new Exception("This Acount Code should not be blank.");
                        throw ex;
                    }
                    if (string.IsNullOrEmpty(modDailyExp.userAc))
                    {
                        Exception ex = new Exception("User Account should not be blank.");
                        throw ex;
                    }
                    if (modDailyExp.EntryDate == null)
                    {
                        Exception ex = new Exception("Entry date should not be blank.");
                        throw ex;
                    }
                    objApp.GetAccCodeSet(modDailyExp.actCode.Trim(), modDailyExp.SiteId.Trim(), out dsLocal);
                    if (dsLocal.Tables[0].Rows.Count == 0)
                    {
                        strMsg += "This Acount Code and Corresponding SiteID not found.";
                    }
                    objApp.GetUserActIncome(modDailyExp.userAc.Trim(), modDailyExp.SiteId.Trim(), out dsLocalIncome);
                    if (dsLocalIncome.Tables[0].Rows.Count == 0)
                    {
                        strMsg += "This User Account and Corresponding SiteID not found.";
                    }
                    if (strMsg == "")
                    {
                        DATA_OK = true;
                    }
                }
                if (DATA_OK == true)
                {
                    objApp = new clsApplication();
                    objApp.GetDailyExp(out dsLocal, modDailyExp.expId.Trim().ToUpper(), myGlobalInstance.CUR_SITEID);
                    dtLocal = dsLocal.Tables[0];
                    dvLocal = new DataView();
                    dvLocal.Table = dtLocal;
                    dvLocal.RowFilter = "expId ='" + modDailyExp.expId.ToString() + "'and SiteId='" + myGlobalInstance.CUR_SITEID + "'";

                    if (dvLocal.Count == 0)
                    { // Add new block
                        drLocal = dtLocal.NewRow();
                        UpdateTheDataRowDailyExp("ADDNEW", ref drLocal);
                        dtLocal.Rows.Add(drLocal);
                    }
                    else
                    {//edit block
                        drLocal = dvLocal[0].Row;
                        drLocal.BeginEdit();
                        UpdateTheDataRowDailyExp("EDIT", ref drLocal);
                        drLocal.EndEdit();
                    }

                    dvLocal.RowFilter = null;
                    objApp.SaveData(dsLocal);

                    btnCancelDailyExp_Click();
                    ShowDialog("Data save successfullly done...", "OK");
                }
                else
                {
                    ShowDialog("Error Message : " + strMsg, "ERROR");
                }
            }
            catch (Exception ex)
            {
                ShowDialog("Error Message : " + ex.Message, "ERROR");
            }
        }
        private void UpdateTheDataRowDailyExp(string OPN_FLAG, ref System.Data.DataRow drLocal)
        {
            try
            {
                if (OPN_FLAG == "ADDNEW")
                {
                    drLocal["expId"] = clsWebLib.RetValidLen(modDailyExp.expId, 200);
                    drLocal["SiteId"] = bplib.clsWebLib.RetValidLen(myGlobalInstance.CUR_SITEID.ToUpper(), 20);
                }

                drLocal["entryDate"] = modDailyExp.EntryDate; 
                drLocal["userAc"] = bplib.clsWebLib.RetValidLen(clsWebLib.ChkDBNull2(modDailyExp.userAc).ToUpper(), 150);
                drLocal["actCode"] = bplib.clsWebLib.RetValidLen(clsWebLib.ChkDBNull2(modDailyExp.actCode), 200);
                drLocal["payBy"] = bplib.clsWebLib.RetValidLen(clsWebLib.ChkDBNull2(modDailyExp.payBy).ToUpper(), 150);
                drLocal["amount"] = bplib.clsWebLib.GetNumData(clsWebLib.ChkDBNull2(modDailyExp.amount));
                drLocal["remarks"] = bplib.clsWebLib.RetValidLen(clsWebLib.ChkDBNull2(modDailyExp.remarks), 255);
                drLocal["UpdateOn"] = bplib.clsWebLib.DateData_AppToDB(DateTime.Now.ToString(), clsWebLib.DB_DATE_FORMAT);
                drLocal["UpdateBy"] = myGlobalInstance.CUR_SITEID;
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                //
            }
        } //eof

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
