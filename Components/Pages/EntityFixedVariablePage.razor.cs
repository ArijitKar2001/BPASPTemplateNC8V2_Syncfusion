using BHSNCJW.BO;
using BPASPTemplateNC8V2.BO;
using bplib;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
using Syncfusion.Blazor.Grids;
using System.Data;

namespace BPASPTemplateNC8V2.Components.Pages
{
    public partial class EntityFixedVariablePage
    {
        [Inject] 
        NavigationManager _navigationManager { get; set; }
        [Inject]
        myGlobal myGlobalInstance { get; set; }

        private bool? canceledMessageBox;

        private string MODULENAME = "ENTITY_FIXED_VARIABLE";
        private bool DataEntry = true;
        private bool SearchTab = true;
        string EntityCount = "";
        string ErrorMessage = "";

        private bool IsVisibleDialog { get; set; } = false;
        private bool IsVisibleConfirmationBtn { get; set; } = true;
        private string DialogHeader = "";
        private string DialogBody = "";
        string DialogHeaderClass = "";
        string DeleteMsgFlag = "";
        string btnMessageOk = "OK";

        private modEntityType modddlEntityType = new modEntityType();
        private List<modEntityType> modddlEntityTypeList = new List<modEntityType>();
        private modEntityFixedVariable modEntityFixed = new modEntityFixedVariable();
        private List<modEntityFixedVariable> modEntityFixedList = new List<modEntityFixedVariable>();
        IQueryable<modEntityFixedVariable> EntityFixedQueryable = null;

        #region Initialization
        protected override void OnInitialized()
        {
            if (myGlobalInstance.CUR_LOGIN_STATE.ToUpper() != "2")
            {
                _navigationManager.NavigateTo("loginPage");
            }

            DivClick("SearchTab");
            LoadSearchData(true, "");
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
                objApp.DeleteFMFixedEntity(modEntityFixed.EntityType, modEntityFixed.Code);
                this.IsVisibleDialog = false;

                DivClick("SearchTab");
                LoadSearchData(false, modddlEntityType.EntityType);
                StateHasChanged();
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
            string stringKey = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(modddlEntityType.EntityType))
                {
                    stringKey = modddlEntityType.EntityType;
                    LoadSearchData(false, stringKey);
                }
            }
            catch (Exception ex)
            {
                ShowDialog(ex.Message, "ERROR");
            }
        }//eof
        public void btnCancelSearch_Click()
        {
            modEntityFixedList = new List<modEntityFixedVariable>();
        }
        public void btnAddEntityFixedVar_Click()
        {
            try
            {
                if (string.IsNullOrEmpty(modddlEntityType.EntityType))
                {
                    Exception ex = new Exception("Please select EntityType.");
                    throw ex;
                }

                modEntityFixed = new modEntityFixedVariable();
                modEntityFixed.EntityType = modddlEntityType.EntityType;
                DivClick("DATAENTRY");
            }
            catch (Exception ex)
            {
                ShowDialog(ex.Message, "ERROR");
            }            
        }
        public void btnSaveEntityFixedData_Click()
        {           
            SaveEntityFixedVariable();
        }
        public void btnCancelEntityFixedData_Click()
        {
            ErrorMessage = "";
            modEntityFixed = new modEntityFixedVariable();
            DivClick("SEARCHTAB");
            LoadSearchData(false, modddlEntityType.EntityType);
        }
        public void OnEntityVariable_CommandClick(CommandClickEventArgs<modEntityFixedVariable> args)
        {
            try
            {
                modEntityFixed = args.RowData;

                if (args.CommandColumn.ButtonOption.Content.ToString().ToUpper() == "EDIT")
                {
                    DivClick("DATAENTRY");
                    
                }
                if (args.CommandColumn.ButtonOption.Content.ToString().ToUpper() == "DELETE")
                {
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

        #region Data Entry Funtion
        private void LoadSearchData(bool IsLoadData, string Key)
        {
            DataSet dsLocal = null;
            DataTable dtLocal = null;
            clsApplication clsApp = null;

            try
            {
                clsApp = new clsApplication();                

                if (IsLoadData)
                {
                    clsApp.GetEntityType(out dsLocal);

                    if (dsLocal.Tables[0].Rows.Count > 0)
                    {
                        string strDsValue = JsonConvert.SerializeObject(dsLocal.Tables[0]);
                        modddlEntityTypeList = JsonConvert.DeserializeObject<List<modEntityType>>(strDsValue)!;
                    }                   
                }
                else
                {
                    clsApp.GetFixedEntityByEntityType(out dsLocal, Key);
                    if (dsLocal.Tables[0].Rows.Count > 0)
                    {
                        string strDsValue = JsonConvert.SerializeObject(dsLocal.Tables[0]);
                        modEntityFixedList = JsonConvert.DeserializeObject<List<modEntityFixedVariable>>(strDsValue)!;
                    }
                    EntityFixedQueryable = modEntityFixedList.AsQueryable();
                }               
            }
            catch (Exception ex)
            {
                ShowDialog(ex.Message, "ERROR");
            }
        }//EOF
        private void SaveEntityFixedVariable()
        {
            System.Data.DataSet dsLocal = null;
            System.Data.DataTable dtLocal = null;
            System.Data.DataRow drLocal = null;
            System.Data.DataView dvLocal = null;
            clsApplication objApp = null;
            bool DATA_OK = false;
            ErrorMessage = "";

            try
            {
                objApp = new clsApplication();

                if (DATA_OK == false)
                {
                    if (string.IsNullOrEmpty(modEntityFixed.Code))
                    {
                        Exception ex = new Exception("Code should not be blank.");
                        throw ex;
                    }
                    if (string.IsNullOrEmpty(modEntityFixed.Description))
                    {
                        Exception ex = new Exception("Description should not be blank.");
                        throw ex;
                    }
                    DATA_OK = true;
                }
                if (DATA_OK == true)
                {
                    objApp = new clsApplication();
                    objApp.GetFixedEntityByEntityType(out dsLocal, modEntityFixed.EntityType.Trim().ToUpper());
                    dtLocal = dsLocal.Tables[0];
                    dvLocal = new DataView();
                    dvLocal.Table = dtLocal;
                    dvLocal.RowFilter = "Entitytype ='" + modEntityFixed.EntityType.ToString() + "' And Code = '" + modEntityFixed.Code.ToString() + "'";

                    if (dvLocal.Count == 0)
                    { // Add new block
                        drLocal = dtLocal.NewRow();
                        UpdateTheDataRowFixedEntity("ADDNEW", ref drLocal);
                        dtLocal.Rows.Add(drLocal);
                    }
                    else
                    {//edit block
                        drLocal = dvLocal[0].Row;
                        drLocal.BeginEdit();
                        UpdateTheDataRowFixedEntity("EDIT", ref drLocal);
                        drLocal.EndEdit();
                    }

                    dvLocal.RowFilter = null;
                    objApp.SaveData(dsLocal);

                    btnCancelEntityFixedData_Click();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;                
            }
        }
        private void UpdateTheDataRowFixedEntity(string OPN_FLAG, ref System.Data.DataRow drLocal)
        {
            try
            {
                if (OPN_FLAG == "ADDNEW")
                {
                    drLocal["EntityType"] = clsWebLib.RetValidLen(modEntityFixed.EntityType, 200);
                }

                drLocal["Code"] = bplib.clsWebLib.RetValidLen(clsWebLib.ChkDBNull2(modEntityFixed.Code).ToUpper(), 150);
                drLocal["Description"] = bplib.clsWebLib.RetValidLen(clsWebLib.ChkDBNull2(modEntityFixed.Description), 200);
                drLocal["Value"] = bplib.clsWebLib.GetNumData(clsWebLib.ChkDBNull2(modEntityFixed.Value));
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
