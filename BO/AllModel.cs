using System.ComponentModel.DataAnnotations;

namespace BPASPTemplateNC8V2.BO
{
    #region Login
    public class modLogin
    {
        [Required]
        public string UserID { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string SITEID { get; set; }

    }
    public class modSITEID
    {
        public string SITEID { get; set; }

    }
    #endregion

    #region Search
    public class modSearchModel
    {        
        public string SearchByValue { get; set; }
        public string Value { get; set; }
    }
    public class modSearchddlModel
    {
        public string ddlSearchByValue { get; set; }
    }
    #endregion

    public class modUpdateIncome()
    {
        [Required]
        public string entryId { get; set; }
        [Required]
        public string months { get; set; }
        [Required]
        public string years { get; set; }
        [Required]
        public string userAc { get; set; }
        [Required]
        public string amount { get; set; }
        [Required]
        public string SiteId { get; set; }
        [Required]
        public string UpdateOn { get; set; }
        [Required]
        public DateTime? EntryDate { get; set; }
    }
    public class modUpdateDailyExp()
    {
        [Required]
        public string expId { get; set; }
        [Required]
        public string userAc { get; set; }
        [Required]
        public string actCode { get; set; }
        [Required]
        public string payBy { get; set; }
        [Required]
        public string amount { get; set; }
        [Required]
        public string remarks { get; set; }
        [Required]
        public string SiteId { get; set; }
        [Required]
        public string UpdateOn { get; set; }
        [Required]
        public DateTime? EntryDate { get; set; }
    }

    public class modEmployee
    {
        [Required]
        public string sysId { get; set; }

        [Required]
        public string empName { get; set; }

        [Required]
        public DateTime? doj { get; set; }

        [Required]
        public decimal salary { get; set; }

        [Required]
        public string department { get; set; }

        public byte[] EmpPic { get; set; }
    }
    public class modUserAccount()
    {
        public string UserAccount { get; set; }
        public string CodeDescription { get; set; }
    }
    public class modAccountCode()
    {
        public string ActCode { get; set; }
        public string CodeDescription { get; set; }
    }

    #region Entity fixed variable
    public class modEntityFixedVariable()
    {
        public string EntityType { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string Value { get; set; }       
    }
    public class modEntityType()
    {
        public string EntityType { get; set; }
    }
    #endregion

    #region Excel Input
    public class modExcelInput()
    {       
        public DateTime? fromDate { get; set; } = DateTime.Now.AddDays(-15);
        public DateTime? toDate { get; set; } = DateTime.Now;
    }
    #endregion


}
