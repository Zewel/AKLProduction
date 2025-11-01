using SweaterDataAccessClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.SecureDataClass
{
    public class YarnReqDAL: DataAccessLayer
    {
        public dynamic GetStyleListForYarnReq(int companyId, DateTime ReqDate, int BuyerId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@CompanyId", companyId));
                aParameters.Add(new SqlParameter("@RequisitionDate", ReqDate));
                aParameters.Add(new SqlParameter("@BuyerId", BuyerId));

                DataTable dt = GetDataTable("StylelistForKnitReq_sp", aParameters, true);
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
        public dynamic GetGRNStock(int styleId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                
                aParameters.Add(new SqlParameter("@styleId", styleId));

                DataSet dt = GetDataSet("GetGRNFReq_sp", aParameters, true);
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

        public dynamic GetBOMCheckList(int styleId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();

                aParameters.Add(new SqlParameter("@styleId", styleId));

                DataSet dt = GetDataSet("GetStyleFBOMCheck_sp", aParameters, true);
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

        public dynamic GetStyleListForBOMCheck(string styleNo = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@StyleNum", styleNo));
                aParameters.Add(new SqlParameter("@KnttFromDate", fromDate));
                aParameters.Add(new SqlParameter("@KnttToDate", toDate));

                DataTable dt = GetDataTable("StyleListFBOMCheck_sp", aParameters, true);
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
