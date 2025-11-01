using KnittingsProduction.Models;
using SweaterDataAccessClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.SecureDataClass
{
    public class BOMDAL: DataAccessLayer
    { 
       



        public dynamic SaveBOMCheck(BOMCheckInfo entity)
        {
            try
            {

                SqlConnectionOpen("Planning_NW");

                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@StyleId", entity.StyleId));
                aParameters.Add(new SqlParameter("@History", entity.StyleHistory));
                aParameters.Add(new SqlParameter("@CreateBy", entity.CreateBy));
                aParameters.Add(new SqlParameter("@BOMCheckExtraTemp", ListToDatatable.ToDataTable(entity.bOMCheckExtraInfos)));
                aParameters.Add(new SqlParameter("@BOMCheckMissingTemp", ListToDatatable.ToDataTable(entity.bOMCheckMissingInfos)));
                aParameters.Add(new SqlParameter("@BOMCheckShadeTemp", ListToDatatable.ToDataTable(entity.bOMCheckShadeInfos)));
                var data = SaveData("SaveBOMCheckInfo_sp", aParameters);

                return data;
            }
            catch (Exception e)
            {
                SqlConnectionClose(true);
                var ex = e;
                throw ;
            }
            finally
            {
                SqlConnectionClose();
            }

        }

        public dynamic BOMCheckReport(string styleNo = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@StyleNumber", styleNo));
                aParameters.Add(new SqlParameter("@FromDate", fromDate));
                aParameters.Add(new SqlParameter("@ToDate", toDate));

                DataTable dt = GetDataTable("BOMAuditList_sp", aParameters, true);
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
