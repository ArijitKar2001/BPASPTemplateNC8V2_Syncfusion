using BHSNCJW.BO;
using bplib;
using Microsoft.AspNetCore.Components;

namespace BPASPTemplateNC8V2.Components.Pages
{
    public partial class BasePage
    {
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

        #region Form Load
        protected override void OnInitialized()
        {
            if (myGlobalInstance.CUR_LOGIN_STATE != "2")
            {
                _navigationManager.NavigateTo("loginPage");
            }

            //If it is using for service page and calling process at initialize, make sure to run one time this method.
            //OnInitialized usually called two times.
        }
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
        #endregion

        #region Data Entry Funtion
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
