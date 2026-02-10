using ConnectionManager.DAL;
using Syncfusion.Blazor.Schedule.Internal;
using System;
using System.Data;
using System.Data.SqlClient;
using static Syncfusion.XlsIO.Parser.Biff_Records.ExternSheetRecord;


namespace BPASPTemplateNC8V2.BO
{
    public class clsEmployee
    {
        public clsEmployee() { }

        // 1. Function to save data into table
        public void SaveData(DataSet dsRef)
        {
            ConnectionManager.DAL.ConManager objCon;
            try
            {
                objCon = new ConnectionManager.DAL.ConManager("1");
                objCon.SaveDataSetThroughAdapter(ref dsRef, false, "1");
            }
            catch (System.Exception ex)
            {
                throw;
            }
            finally
            {
                objCon = null;
            }

        }

        // 2. Function to check if employee exists or not
        public bool IsDataExist(string empName, string department)
        {
            DataSet outDsRef;
            bool isExist = false;
            string dbQuery = @"SELECT COUNT(1) 
                               FROM tblEmployee 
                               WHERE empName = @empName 
                               AND department = @department";
            try
            {
                // Create connection and run the query and save the data into outDsRef
                ConManager objCon = new ConManager("1");
                objCon.OpenDataSetThroughAdapter(dbQuery, out outDsRef, false, false, "", "1");
                DataTable empDataTbl = outDsRef.Tables[0];

                // If employee is present
                if (empDataTbl.Rows.Count > 0)
                {
                    isExist = true;
                }
                // If employee is not present
                else
                {
                    isExist = false;
                }
            }
            // If exception throw the process
            catch (Exception e)
            {
                isExist = false;
            }
            // Final return
            return isExist;
        }

        // 3. Get all employee data from the table
        public DataSet GetEmployeeData()
        {
            DataSet ds;
            string query = "SELECT * FROM tblEmployee";

            ConManager objCon = new ConManager("1");
            objCon.OpenDataSetThroughAdapter(query, out ds, false, false, "", "1");

            return ds;
        }

    }
}
