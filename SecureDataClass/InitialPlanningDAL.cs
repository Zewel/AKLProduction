using SweaterDataAccessClass;
using KnittingsProduction.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.SecureDataClass
{
    public class InitialPlanningDAL : DataAccessLayer
    {
        public dynamic GetInitialPlanningList(int yearId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@YearId", yearId));
                DataSet dt = GetDataSet("InitialPlanningList_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic GetWorkableMuniteFCalCuMcn(int year,int leadTime, DateTime startDate, DateTime endDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@YearId", year));
                aParameters.Add(new SqlParameter("@LeadTime", leadTime));
                aParameters.Add(new SqlParameter("@StartDate", startDate));
                aParameters.Add(new SqlParameter("@EndDate", endDate));
                DataTable dt = GetDataTable("GetWorkableMuniteFCalCuMcn", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }

        
    }
}
