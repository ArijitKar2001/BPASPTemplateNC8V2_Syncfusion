using bplib;
using Microsoft.AspNetCore.Components;
using Syncfusion.Blazor.Grids;
using Syncfusion.Blazor.Navigations;
using Syncfusion.Blazor.Notifications;
using static BPASPTemplateNC8V2.Components.Pages.AppControl;

namespace BPASPTemplateNC8V2.Components.Pages
{
    public partial class AppControl
    {
        [Inject]
        NavigationManager _navigationManager { get; set; }
        [Inject]
        myGlobal myGlobalInstance { get; set; }

        // Specifies the value of TreeView component ExpanOn property.
        public ExpandAction Expand = ExpandAction.Click;
        private bool IsVisibleDialog { get; set; } = false;
        private bool IsVisibleConfirmationBtn { get; set; } = true;
        private string DialogHeader = "";
        private string DialogBody = "";
        string DialogHeaderClass = "";

        #region Form Load
        protected override void OnInitialized()
        {
            base.OnInitialized();
            //Transaction
            tranTreeData.Add(new TreeData { NodeId = "101", NodeText = "Daily Expenses Update", IconCss = "e-icons e-transaction-icon", NodeTag = "DAILY_EXPENSE"});
            tranTreeData.Add(new TreeData { NodeId = "102", NodeText = "Income Update", IconCss = "e-icons e-transaction-icon", NodeTag = "INCOME_UPDATE" });
            tranTreeData.Add(new TreeData { NodeId = "103", NodeText = "Employee", IconCss = "e-icons e-exit-icon", NodeTag = "EMPLOYEE" });
            tranTreeData.Add(new TreeData { NodeId = "104", NodeText = "Periodical Update", IconCss = "e-icons e-multiline-icon", HasChild = true, NodeTag = "" });
            tranTreeData.Add(new TreeData { NodeId = "104-1", NodeText = "Budget Update", IconCss = "e-icons e-transaction-icon", NodeTag = "BASE", Pid = "104" });
            tranTreeData.Add(new TreeData { NodeId = "104-2", NodeText = "Account Code Set", IconCss = "e-icons e-transaction-icon", NodeTag = "ACC_CODESET", Pid = "104" });

            //Report
            reportTreeData.Add(new TreeData { NodeId = "201", NodeText = "Report & View", IconCss = "e-icons e-repo-views-icon", NodeTag = "REPORT_VIEWS1" });
            reportTreeData.Add(new TreeData { NodeId = "202", NodeText = "SQL Manager", IconCss = "e-icons e-db-icon", NodeTag = "SQL_MANAGER" });

            //System
            sytemTreeData.Add(new TreeData { NodeId = "301", NodeText = "System Variable", IconCss = "e-icons e-settings-icon", NodeTag = "ENTITY_FIXED_VARIABLE" });
            sytemTreeData.Add(new TreeData { NodeId = "302", NodeText = "Browser Compatibility", IconCss = "e-icons e-brows-icon", NodeTag = "OPEN" });

            //Exit
            exitTreeData.Add(new TreeData { NodeId = "401", NodeText = "Exit", IconCss = "e-icons e-exit-icon", NodeTag = "EXIT" });
            exitTreeData.Add(new TreeData { NodeId = "402", NodeText = "About", IconCss = "e-icons e-about-icon", NodeTag = "ABOUT" });
            exitTreeData.Add(new TreeData { NodeId = "403", NodeText = "Notes", IconCss = "e-icons e-multiline-icon", HasChild = true,});
            exitTreeData.Add(new TreeData { NodeId = "403-1", NodeText = "Release", IconCss = "e-icons e-release-icon", Pid = "403", NodeTag = "RELEASE" });
            exitTreeData.Add(new TreeData { NodeId = "403-2", NodeText = "Updates", IconCss = "e-icons e-update-icon", Pid = "403", NodeTag = "UPDATES" });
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

        #region Data Entry Event
        public void btnClose_Click()
        {
            _navigationManager.NavigateTo("home");
        }
        private void OnNodeSelected_Click(NodeSelectEventArgs args)
        {
            try
            {
                var selectedNode = args.NodeData;

                string NoteTag = FindNodeTagByNodeId(selectedNode.Id);

                if (!string.IsNullOrEmpty(NoteTag))
                {
                    SwitchMenu(NoteTag);
                }
            }
            catch (Exception ex)
            {
                ShowDialog(ex.Message, "ERROR");
            }
            
        }//eof
        #endregion

        #region Common Funtion
        public string FindNodeTagByNodeId(string nodeId)
        {
            string tag = "";
            try
            {
                if (tag == "")
                {
                    foreach (TreeData node in tranTreeData)
                    {
                        if (node.NodeId == nodeId)
                        {
                            tag = node.NodeTag;
                        }
                    }
                }

                if (tag == "")
                {
                    foreach (TreeData node in reportTreeData)
                    {
                        if (node.NodeId == nodeId)
                        {
                            tag = node.NodeTag;
                        }
                    }
                }

                if (tag == "")
                {
                    foreach (TreeData node in sytemTreeData)
                    {
                        if (node.NodeId == nodeId)
                        {
                            tag = node.NodeTag;
                        }
                    }
                }

                if (tag == "")
                {
                    foreach (TreeData node in exitTreeData)
                    {
                        if (node.NodeId == nodeId)
                        {
                            tag = node.NodeTag;
                        }
                    }
                }

                return tag;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //private void SwitchMenu(string NodeFlag)
        //{
        //    string Message = "";
        //    string[] nodeTag = { "EXIT", "ABOUT", "RELEASE", "UPDATES", "REPORT_VIEWS1" };

        //    if (!nodeTag.Contains(NodeFlag))
        //    {
        //        clsWebUISecurityControl.CheckUserAccess(myGlobal.CUR_USER_ID, NodeFlag.ToUpper(), ref Message);
        //        if (Message.Length > 0)
        //        {
        //            Exception ex = new Exception(Message);
        //            throw ex;
        //        }
        //    }           

        //    try
        //    {
        //        switch (NodeFlag.ToUpper())
        //        {
        //            case "BASE":
        //                _navigationManager.NavigateTo("/BasePage");
        //                break;

        //            case "INCOME_UPDATE":
        //                _navigationManager.NavigateTo("/IncomeUpdate");
        //                break;

        //            case "DAILY_EXPENSE":
        //                _navigationManager.NavigateTo("/DayliExpensePage");
        //                break;

        //            case "ENTITY_FIXED_VARIABLE":
        //                _navigationManager.NavigateTo("/EntityFixedVariable");
        //                break;

        //            case "EXIT":
        //                myGlobal.Reset();
        //                _navigationManager.NavigateTo("/");
        //                break;

        //            case "ABOUT":
        //                _navigationManager.NavigateTo("/About");
        //                break;

        //            case "RELEASE":
        //                _navigationManager.NavigateTo("/About");
        //                break;

        //            case "UPDATES":
        //                _navigationManager.NavigateTo("/About");
        //                break;

        //            case "REPORT_VIEWS1":
        //                _navigationManager.NavigateTo("/ReportView");
        //                break;

        //            default:
        //                break;

        //        }
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        private void SwitchMenu(string NodeFlag)
        {
            string Message = "";
            string[] nodeTag = { "EXIT", "ABOUT", "RELEASE", "UPDATES", "REPORT_VIEWS1", "BASE" };

            if (!nodeTag.Contains(NodeFlag))
            {
                if (string.IsNullOrWhiteSpace(myGlobalInstance.CUR_USER_ID))
                {
                    Exception ex = new Exception("User not found. Please login again...");
                    throw ex;
                }

                clsWebUISecurityControl.CheckUserAccess(myGlobalInstance.CUR_USER_ID, NodeFlag.ToUpper(), ref Message);
                if (Message.Length > 0)
                {
                    Exception ex = new Exception(Message);
                    throw ex;
                }
            }

            try
            {
                switch (NodeFlag.ToUpper())
                {
                    case "BASE":
                        _navigationManager.NavigateTo("BasePage");
                        break;

                    case "INCOME_UPDATE":
                        _navigationManager.NavigateTo("ABOUT");
                        break;

                    case "DAILY_EXPENSE":
                        _navigationManager.NavigateTo("DayliExpensePage");
                        break;

                    case "EMPLOYEE":
                        _navigationManager.NavigateTo("Employee");
                        break;

                    case "ENTITY_FIXED_VARIABLE":
                        _navigationManager.NavigateTo("EntityFixedVariable");
                        break;

                    case "EXIT":
                        myGlobalInstance = new myGlobal();
                        goToDefaultPage();
                        break;

                    case "ABOUT":
                        _navigationManager.NavigateTo("About");
                        break;

                    case "RELEASE":
                        _navigationManager.NavigateTo("About");
                        break;

                    case "UPDATES":
                        _navigationManager.NavigateTo("About");
                        break;

                    case "REPORT_VIEWS1":
                        _navigationManager.NavigateTo("ReportView");
                        break;

                    default:
                        break;

                }
            }
            catch (Exception ex)
            {
                ShowDialog("Error message : " + ex.Message,"ERROR");
            }
        }//eof
        private void goToDefaultPage()
        {
            if (_navigationManager.Uri.Contains("/BPASPTemplateNC8V2"))
            {
                _navigationManager.NavigateTo("/BPASPTemplateNC8V2/");
            }
            else
            {
                _navigationManager.NavigateTo("/");
            }
        }//eof
        #endregion

        #region Model
        public class TreeData
        {
            public string NodeId { get; set; }
            public string NodeText { get; set; }
            public string IconCss { get; set; }
            public bool HasChild { get; set; }
            public string Pid { get; set; }
            public string NodeTag { get; set; }
        }
        private List<TreeData> tranTreeData = new List<TreeData>();

        private List<TreeData> reportTreeData = new List<TreeData>();

        private List<TreeData> sytemTreeData = new List<TreeData>();

        private List<TreeData> exitTreeData = new List<TreeData>();

        private List<TreeData> employeeTreeData = new List<TreeData>();
        #endregion

    }
}
