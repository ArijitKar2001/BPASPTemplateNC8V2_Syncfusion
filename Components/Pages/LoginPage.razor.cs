using BPASPTemplateNC8V2.BO;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
using Syncfusion.Blazor.Notifications;
using Syncfusion.Blazor.Popups;

namespace BPASPTemplateNC8V2.Components.Pages
{
    public partial class LoginPage
    {
        [Inject]
        NavigationManager _navigationManager {  get; set; }
        [Inject]
        myGlobal myGlobalInstance { get; set; }

        modLogin Login = new modLogin();
        public List<modSITEID> SiteIDList = new List<modSITEID>();

        private bool IsVisibleDialog { get; set; } = false;
        private bool IsVisibleConfirmationBtn { get; set; } = true;
        private string DialogHeader = "";
        private string DialogBody = "";
        string DialogHeaderClass = "";

        #region Dialog Box
        private void ShowDialog(string MesageText, string MessateType)
        {
            this.IsVisibleDialog = true;
            this.IsVisibleConfirmationBtn = true;

            if (MessateType.ToUpper() == "OK")
            {
                this.DialogHeader = "OK";
                this.DialogBody = MesageText;
                DialogHeaderClass = "ok-header";  // Assign CSS class for OK
            }
            if (MessateType.ToUpper() == "ERROR")
            {
                this.DialogHeader = "ERROR";
                this.DialogBody = MesageText;
                DialogHeaderClass = "error-header";  // Assign CSS class for ERROR
            }
        }

        private void CloseDialog()
        {
            this.IsVisibleDialog = false;
        }
        #endregion

        #region Page Load
        protected override void OnInitialized()
        {
            loadSite();
        }
        #endregion

        #region Customized Function
        private void ControlLogIn()
        {
            string Message = string.Empty;
            string strgroup = "";
            int LOGIN_STATUS = 0;

            bplib.clsWebUISecurityControl objSeqCtl = new bplib.clsWebUISecurityControl();
            bplib.clsAppSeq objApp = new bplib.clsAppSeq();

            try
            {
                // Checking the user access
                if (objSeqCtl.CheckNormalUser(Login.UserID.ToUpper().ToString(), Login.Password.ToUpper().ToString(), ref LOGIN_STATUS, ref Message, ref strgroup) == false)
                {
                    System.Exception ex = new Exception("Probably you are not authorized to access this application. Please contact system administrator.");
                    throw (ex);
                }
                else
                {
                    // Checking the Site access 
                    if (objApp.CheckUserAccToSite(Login.UserID.ToUpper().ToString(), Login.SITEID.ToString().Trim().ToUpper(), ref LOGIN_STATUS, ref Message) == false)
                    {
                        System.Exception ex = new Exception("Probably you are not authorized to access this site. Please contact system administrator.");
                        throw (ex);
                    }
                    else
                    {
                        //myGlobal.CUR_USER_ID = Login.UserID;
                        //myGlobal.CUR_SITEID = Login.SITEID;
                        //myGlobal.CUR_LOGIN_STATE = LOGIN_STATUS.ToString();

                        myGlobalInstance.CUR_USER_ID = Login.UserID;
                        myGlobalInstance.CUR_SITEID = Login.SITEID;
                        myGlobalInstance.CUR_LOGIN_STATE = LOGIN_STATUS.ToString();

                        _navigationManager.NavigateTo("home");
                    }
                }
            }
            catch (System.Exception ex)
            {
                //bplib.clsAppSeq.CreateUserLog(this.TextUserID.Text.ToLower(), "Login", "FAILED");

                Login.UserID = "";
                Login.Password = "";

                ShowDialog("Log In Failed..... \nProbably you are not authorized to access this application. Please contact system administrator.", "ERROR");
            }
            finally
            {
                objSeqCtl = null;
                objApp = null;
                Login.UserID = "";
                Login.Password = "";
            }
        }// end function.
        private void loadSite()
        {
            System.Data.DataSet dsLocal = null;
            bplib.clsWebUISecurityControl objApp = null;

            try
            {
                objApp = new bplib.clsWebUISecurityControl();
                objApp.getSites(out dsLocal);

                if (dsLocal.Tables[0].Rows.Count > 0)
                {
                    string strDsValue = JsonConvert.SerializeObject(dsLocal.Tables[0]);
                    SiteIDList = JsonConvert.DeserializeObject<List<modSITEID>>(strDsValue);
                }
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objApp = null;
                dsLocal = null;
            }
        }//eof
        #endregion

    }
}
