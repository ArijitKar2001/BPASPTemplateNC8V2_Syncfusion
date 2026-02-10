using BPASPTemplateNC8V2;
using BPASPTemplateNC8V2.BO;
using BPASPTemplateNC8V2.Components.Pages;
using Microsoft.AspNetCore.Components;
using Syncfusion.Blazor.CircularGauge.Internal;
using System.Data;

namespace BHSNCJW.BO
{
    public class clsApplication
    {

        public clsApplication() { }

        public void SaveData(System.Data.DataSet dsRef)
        {
            ConnectionManager.DAL.ConManager objCon;
            try
            {
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.SaveDataSetThroughAdapter(ref dsRef, false, "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End of Function
        public void GetEmployee(out System.Data.DataSet dsRef, string strEmpID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select *, FORMAT(DateOfBirth, 'dd-MMM-yyyy') as DOB from tblEmployee ";
                if (strEmpID.Trim() != "")
                {
                    strSql += " where EmpID = '" + strEmpID.Trim() + "' ";
                }

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function

        #region TblUser CRUD
        public void GetFMUser(out System.Data.DataSet dsRef, string strFMUserID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select * from tblUser ";
                if (strFMUserID.Trim() != "")
                {
                    strSql += " where UserID = '" + strFMUserID.Trim() + "' ";
                }

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function\
        public void DeleteFMUser(string strFMUserID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Delete from tblUser where UserID = '" + strFMUserID.Trim() + "' ";
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenConnection("1");
                objCon.BeginTransaction();
                objCon.ExecuteNonQueryWrapper(strSql, true, "1");
                objCon.CommitTransaction();
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        #endregion

        #region TblUser_Site CRUD
        public void GetFMSiteID(out System.Data.DataSet dsRef, string strFMSiteID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select * from USER_SITE ";
                if (strFMSiteID.Trim() != "")
                {
                    strSql += " where SITEID = '" + strFMSiteID.Trim() + "' ";
                }

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function\
        public void DeleteFMSiteID(string strFMSiteID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Delete from USER_SITE where Siteid = '" + strFMSiteID.Trim() + "' ";
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenConnection("1");
                objCon.BeginTransaction();
                objCon.ExecuteNonQueryWrapper(strSql, true, "1");
                objCon.CommitTransaction();
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        public void GetFMAllSiteID(out System.Data.DataSet dsRef)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select SiteId from USER_SITE ";

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }
        #endregion

        #region USER_ACC_IN_SITE CRUD
        public void GetFMUserAllAccSite(out System.Data.DataSet dsRef, string strFMUser)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select * from USER_ACC_IN_SITE where userID = '" + strFMUser + "' ";


                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        public void DeleteFMUserAccSite(string userid,string siteid)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Delete from USER_ACC_IN_SITE where userID = '" + userid + "' and SiteID='"+ siteid + "' ";
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenConnection("1");
                objCon.BeginTransaction();
                objCon.ExecuteNonQueryWrapper(strSql, true, "1");
                objCon.CommitTransaction();
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        #endregion

        #region USER_ACC_MANAGER CRUD
        public void GetFMUserAllAccManager(out System.Data.DataSet dsRef, string strFMUser)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select * from USER_ACC_MANAGER where userID = '" + strFMUser + "' ";


                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        public void GetFMUserAllModuleName(out System.Data.DataSet dsRef)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select * from ApplicationModule";
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        public void DeleteFMUserAccManager(string userid, string moduleName)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Delete from USER_ACC_MANAGER where userID = '" + userid + "' and MODULENAME='" + moduleName + "' ";
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenConnection("1");
                objCon.BeginTransaction();
                objCon.ExecuteNonQueryWrapper(strSql, true, "1");
                objCon.CommitTransaction();
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        public bool GetFMUserAccessCheck(string UserID, string moduleName)
        {
            ConnectionManager.DAL.ConManager objCon;
            System.Data.DataSet dsRef=null;
            string strSql = "";
            try
            {
                strSql = "Select * from USER_ACC_MANAGER where userID = '" + UserID + "' and MODULENAME='" + moduleName + "' ";


                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
                if(dsRef.Tables[0].Rows.Count>0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        #endregion

        #region EntityFixedVariables CRUD
        public void GetFixedEntityByEntityType(out System.Data.DataSet dsRef, string entityType)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select * from EntityFixedVariables where Entitytype= '" + entityType + "'";
                
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function\
        public void GetEntityType(out System.Data.DataSet dsRef)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select Distinct(EntityType) Entitytype from EntityFixedVariables";


                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        public void DeleteFMFixedEntity(string entityType, string entityCode)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Delete from EntityFixedVariables where entitytype= '" + entityType + "' and code= '" + entityCode + "'";
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenConnection("1");
                objCon.BeginTransaction();
                objCon.ExecuteNonQueryWrapper(strSql, true, "1");
                objCon.CommitTransaction();
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        #endregion

        #region tblAcCodeSet CRUD
        public void GetAccCodeSet(string actCode, string siteID, out System.Data.DataSet dsRef)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select * from tblAcCodeSet where actCode= '" + actCode + "' and SiteID= '" + siteID + "'";


                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function\
        public void GetUserBySITEID(string SITEID, out System.Data.DataSet dsRef)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = @"select distinct(B.code + ' : ' + A.userAc) CodeDescription, A.userAc as UserAccount 
                from tblIncome A 
                left outer join EntityFixedVariables B on A.userAc=B.Description 
                where SiteId='" + SITEID + "' " +
                "And B.Code IS NOT NULL";

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        public void GetAccCodeBySITEID(string SITEID, out System.Data.DataSet dsRef)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = @"select distinct(actCode+' : '+Descriptions) as CodeDescription , actCode
                from tblAcCodeSet 
                where SiteId = '" + SITEID + "' " +
                "And Descriptions IS NOT NULL";

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        public void DeleteAccCodeSet(string accCode, string SiteID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Delete from tblAcCodeSet where actcode= '" + accCode + "' and siteID= '" + SiteID + "'";
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenConnection("1");
                objCon.BeginTransaction();
                objCon.ExecuteNonQueryWrapper(strSql, true, "1");
                objCon.CommitTransaction();
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        #endregion

        #region tblBudget CRUD
        public void GetBudget(out System.Data.DataSet dsRef, string budgetCode, string siteID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select * from tblBudget where budgetCode= '" + budgetCode + "' and SiteID= '" + siteID + "'";


                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function\
        public void DeleteBudget(string budgetCode, string SiteID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Delete from tblBudget where budgetCode = '" + budgetCode + "' and siteID= '" + SiteID + "'";
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenConnection("1");
                objCon.BeginTransaction();
                objCon.ExecuteNonQueryWrapper(strSql, true, "1");
                objCon.CommitTransaction();
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        #endregion

        #region tblIncome CRUD
        public void GetIncomeAll(string SITEID, string Key, out System.Data.DataSet dsRef)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select * from tblIncome " +
                    "Where SiteId = '" + SITEID + "'";

                if(Key != "")
                {
                    strSql += " And " + Key;
                }

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function\
        public void GetIncome(out System.Data.DataSet dsRef, string entryId, string siteID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select * from tblIncome where entryId= '" + entryId + "' and SiteID= '" + siteID + "'";


                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function\
        public void DeleteIncome(string entryId, string SiteID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Delete from tblIncome where entryId = '" + entryId + "' and siteID= '" + SiteID + "'";
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenConnection("1");
                objCon.BeginTransaction();
                objCon.ExecuteNonQueryWrapper(strSql, true, "1");
                objCon.CommitTransaction();
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function
        #endregion

        #region tblDailyExp CRUD
        public void GetDailyExpAll(string SITEID, string Key, out System.Data.DataSet dsRef)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select * from tblDailyExp Where SiteId = '" + SITEID + "'";

                if (Key != "")
                {
                    strSql += " And " + Key;
                }

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function\
        public void GetDailyExp(out System.Data.DataSet dsRef, string expId, string siteID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Select * from tblDailyExp where expId= '" + expId + "' and SiteID= '" + siteID + "'";


                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function\
        public void GetUserActIncome(string userAc, string siteID, out System.Data.DataSet dsRef)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";

            try
            {
                strSql = "Select * from tblIncome where userAc= '" + userAc + "' and SiteID= '" + siteID + "'";

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(strSql, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function\
        public void DeleteDailyExp(string expId, string SiteID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string strSql = "";
            try
            {
                strSql = "Delete from tblDailyExp where expId = '" + expId + "' and siteID= '" + SiteID + "'";
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenConnection("1");
                objCon.BeginTransaction();
                objCon.ExecuteNonQueryWrapper(strSql, true, "1");
                objCon.CommitTransaction();
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }//End Function 
        #endregion

        #region SqlQuery Tran
        public void GetSQLOutput(string sqlQuery, out DataSet dsRef)
        {
            ConnectionManager.DAL.ConManager objCon;
            try
            {
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenDataSetThroughAdapter(sqlQuery, out dsRef, false, false, "", "1");
            }
            catch (System.Exception ex)
            {
                throw (ex);
            }
            finally
            {
                objCon = null;
            }
        }
        #endregion

        #region EMPLOYEE CRUD

        //public List<modEmployee> GetEmployees()
        //{
        //    DataSet ds;
        //    List<modEmployee> list = new();

        //    GetEmployee(out ds, "");

        //    foreach (DataRow row in ds.Tables[0].Rows)
        //    {
        //        list.Add(new modEmployee
        //        {
        //            sysId = row["sysId"].ToString(),
        //            name = row["EmpName"].ToString(),
        //            designation = row["Designation"].ToString(),
        //            contactNo = row["ContactNo"].ToString(),
        //            EntryDate = row["DateOfBirth"] == DBNull.Value
        //                ? null
        //                : Convert.ToDateTime(row["DateOfBirth"])
        //        });
        //    }

        //    return list;
        //}

        //public void SaveEmployee(modEmployee emp)
        //{
        //    DataSet ds;

        //    GetEmployee(out ds, "");

        //    DataRow row = ds.Tables[0].NewRow();

        //    row["EmpID"] = emp.id;
        //    row["EmpName"] = emp.name;
        //    row["Designation"] = emp.designation;
        //    row["ContactNo"] = emp.contactNo;
        //    row["DateOfBirth"] = emp.EntryDate ?? (object)DBNull.Value;

        //    ds.Tables[0].Rows.Add(row);

        //    SaveData(ds);
        //}

        //public void UpdateEmployee(modEmployee emp)
        //{
        //    DataSet ds;

        //    GetEmployee(out ds, emp.id);

        //    if (ds.Tables[0].Rows.Count == 0)
        //        throw new Exception("Employee not found.");

        //    DataRow row = ds.Tables[0].Rows[0];

        //    row["EmpName"] = emp.name;
        //    row["Designation"] = emp.designation;
        //    row["ContactNo"] = emp.contactNo;
        //    row["DateOfBirth"] = emp.EntryDate ?? (object)DBNull.Value;

        //    SaveData(ds);
        //}

        public void DeleteEmployee(string empID)
        {
            ConnectionManager.DAL.ConManager objCon;
            string sql;

            try
            {
                sql = $"DELETE FROM tblEmployee WHERE EmpID = '{empID}'";

                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.OpenConnection("1");
                objCon.BeginTransaction();
                objCon.ExecuteNonQueryWrapper(sql, true, "1");
                objCon.CommitTransaction();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                objCon = null;
            }
        }

        //public List<modEmployee> SearchEmployees(modSearchModel model)
        //{
        //    List<modEmployee> list = new();
        //    DataSet ds;
        //    string key = "";

        //    if (!string.IsNullOrWhiteSpace(model.Value))
        //    {
        //        switch (model.SearchBy)
        //        {
        //            case "ID":
        //                key = $"EmpID LIKE '%{model.Value}%'";
        //                break;

        //            case "Name":
        //                key = $"EmpName LIKE '%{model.Value}%'";
        //                break;

        //            case "Designation":
        //                key = $"Designation LIKE '%{model.Value}%'";
        //                break;
        //        }
        //    }

        //    string sql = "SELECT * FROM tblEmployee";

        //    if (key != "")
        //        sql += " WHERE " + key;

        //    GetSQLOutput(sql, out ds);

        //    foreach (DataRow row in ds.Tables[0].Rows)
        //    {
        //        list.Add(new modEmployee
        //        {
        //            id = row["EmpID"].ToString(),
        //            name = row["EmpName"].ToString(),
        //            designation = row["Designation"].ToString(),
        //            contactNo = row["ContactNo"].ToString(),
        //            EntryDate = row["DateOfBirth"] == DBNull.Value
        //                ? null
        //                : Convert.ToDateTime(row["DateOfBirth"])
        //        });
        //    }

        //    return list;
        //}

        #endregion


    }
}
