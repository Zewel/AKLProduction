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
    public class LinkingDAL : DataAccessLayer
    {
        public dynamic GetLinkingStyleBullelinList(int styleId=0)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@StyleCode", styleId));
                DataTable dt = GetDataTable("StyleLinkingBullelinList_sp", aParameters, true);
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

        public dynamic GetLinkingList(int companyId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@companyId", companyId));
                DataTable dt = GetDataTable("SendToLinkingAllList_sp", aParameters,  true);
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



        public dynamic GetLinkingStyleList(int companyId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", companyId));
                DataTable dt = GetDataTable("StyleListForLinking_sp", aParameters, true);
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


        public dynamic SaveSendToLink(SendToLinkMaster sendToLinkMaster)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@SendToLinkkingCode", sendToLinkMaster.SendToLinkingCode));
                aParameters.Add(new SqlParameter("@LinkingUnit", sendToLinkMaster.LinkingUnit));
                aParameters.Add(new SqlParameter("@KnittingUnit", sendToLinkMaster.CompanyId));
                aParameters.Add(new SqlParameter("@StyleId", sendToLinkMaster.StyleId));
                aParameters.Add(new SqlParameter("@PoCode", sendToLinkMaster.PoCode));
                aParameters.Add(new SqlParameter("@TotalQty", sendToLinkMaster.TotalQty));
                aParameters.Add(new SqlParameter("@ResponsiblePerson", sendToLinkMaster.ResponsiblePerson));
                aParameters.Add(new SqlParameter("@CreateBy", sendToLinkMaster.CreateBy));
                aParameters.Add(new SqlParameter("@SendToLinkDetailsData", ListToDatatable.ToDataTable(sendToLinkMaster.SendToLinkDetailsList)));
                var data = SaveData("SaveSendToLink_sp", aParameters, true);
                return data;
            }
            catch (Exception ex)
            {


                throw new ArgumentException("", ex);
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic GetinkingLineList(int factoryId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@factoryId", factoryId));

                DataTable dt = GetDataTable("GetAllLinkingLine_sp", aParameters, true);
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



        public dynamic SaveLinkingLineAllocate(DailyLinkingLineAllocation dailyAllocation)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@LineStyleManPowerId", dailyAllocation.LineStyleManPowerId));
                aParameters.Add(new SqlParameter("@LinkingLineId", dailyAllocation.LinkingLineId));
                aParameters.Add(new SqlParameter("@FactoryId", dailyAllocation.FactoryId));
                aParameters.Add(new SqlParameter("@StyleId", dailyAllocation.StyleId));
                aParameters.Add(new SqlParameter("@LinkingDate", dailyAllocation.LinkingDate));
                aParameters.Add(new SqlParameter("@LinkingSMV", dailyAllocation.LinkingSMV));
                aParameters.Add(new SqlParameter("@TirmmingSMV", dailyAllocation.TirmmingSMV));
                aParameters.Add(new SqlParameter("@MendingSMV", dailyAllocation.MendingSMV));
                aParameters.Add(new SqlParameter("@BartackSMV", dailyAllocation.BartackSMV));
                aParameters.Add(new SqlParameter("@OverLockSMV", dailyAllocation.OverLockSMV));
                aParameters.Add(new SqlParameter("@OtherSMV", dailyAllocation.OtherSMV));
                aParameters.Add(new SqlParameter("@LinkingMan", dailyAllocation.LinkingMan));
                aParameters.Add(new SqlParameter("@TrimmingMan", dailyAllocation.TrimmingMan));
                aParameters.Add(new SqlParameter("@MendingMan", dailyAllocation.MendingMan));
                aParameters.Add(new SqlParameter("@BartackMan", dailyAllocation.BartackMan));
                aParameters.Add(new SqlParameter("@OverlockMan", dailyAllocation.OverlockMan));
                aParameters.Add(new SqlParameter("@OtherMan", dailyAllocation.OtherMan));
                aParameters.Add(new SqlParameter("@CreateBy", dailyAllocation.CreateBy));
                aParameters.Add(new SqlParameter("@CreateDate", dailyAllocation.CreateDate));
                aParameters.Add(new SqlParameter("@UpdateBy", dailyAllocation.UpdateBy));
                aParameters.Add(new SqlParameter("@UpdateDate", dailyAllocation.UpdateDate));
                aParameters.Add(new SqlParameter("@WorkingHour", dailyAllocation.WorkingHour));
               var data = SaveData("SaveDailyLinkingLineAllocate_sp", aParameters, true);
                return data;
            }
            catch (Exception ex)
            {


                throw new ArgumentException("", ex);
            }
            finally
            {
                SqlConnectionClose();
            }
        }

        public dynamic DailyLinkinglineAllocate(int factoryId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@factoryId", factoryId));

                DataTable dt = GetDataTable("DailyLinkingLineAllocateList_sp", aParameters, true);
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



        public dynamic GetDailyLinkingList(int companyId, DateTime LinkingDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", companyId));
                aParameters.Add(new SqlParameter("@ProductionDate", LinkingDate));
                DataTable dt = GetDataTable("FactoryWiseDailyLinkingStyleList_sp", aParameters, true);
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

        public dynamic GetDailyLinkingPoList(int styleId, int factoryId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@LinkingLine", styleId));
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                DataTable dt = GetDataTable("GetDailyLinkingPoList_sp", aParameters, true);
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


        public dynamic GetDailyLinkingPoSizeList(int PoId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@PoId", PoId));
                DataTable dt = GetDataTable("LinkingPoSizeList_sp", aParameters, true);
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



        public dynamic SaveLinkingProduction(DailyLinkingProductionMaster dailyLinkingProductionMaster)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", dailyLinkingProductionMaster.FactoryId));
                aParameters.Add(new SqlParameter("@LineStyleManPowerId", dailyLinkingProductionMaster.LineStyleManPowerId));
                aParameters.Add(new SqlParameter("@StyleId", dailyLinkingProductionMaster.StyleId));
                aParameters.Add(new SqlParameter("@CreateBy", dailyLinkingProductionMaster.CreateBy));
                aParameters.Add(new SqlParameter("@CreateDate", dailyLinkingProductionMaster.CreateDate));
                aParameters.Add(new SqlParameter("@UpdateBy", dailyLinkingProductionMaster.UpdateBy));
                aParameters.Add(new SqlParameter("@UpdateDate", dailyLinkingProductionMaster.UpdateDate));
                aParameters.Add(new SqlParameter("@LinkingDate", dailyLinkingProductionMaster.LinkingDate));

                aParameters.Add(new SqlParameter("@GoodsItemId", dailyLinkingProductionMaster.GoodsItemId));
                aParameters.Add(new SqlParameter("@LinkingProductionDetails", ListToDatatable.ToDataTable( dailyLinkingProductionMaster.DailyLinkingProductionDetailsList)));
                
                var data = SaveData("SaveDailyLinkingProduction_sp", aParameters, true);
                return data;
            }
            catch (Exception ex)
            {

                throw new ArgumentException("", ex);
            }
            finally
            {
                SqlConnectionClose();
            }
        }


        public dynamic GetDailyLinkingAllList( int factoryId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                DataTable dt = GetDataTable("DailyLinkingProductionList_sp", aParameters, true);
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


        public dynamic GetDailyLinkingEffList(int companyId, DateTime LinkingDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", companyId));
                aParameters.Add(new SqlParameter("@LinkingDate", LinkingDate));
                DataTable dt = GetDataTable("DailyLinkingProductionListWithEff_sp", aParameters, true);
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


        public dynamic PreviousStyleLinkingSMV(int companyId, int styleId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", companyId));
                aParameters.Add(new SqlParameter("@StyleId", styleId));
                DataTable dt = GetDataTable("PreviousLinkingSMV_sp", aParameters, true);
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

        public dynamic GetDailyLinkingTarget(int companyId, DateTime LinkingDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", companyId));
                aParameters.Add(new SqlParameter("@LinkingDate", LinkingDate));
                DataTable dt = GetDataTable("DailyLinkingTarget_sp", aParameters, true);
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
        public dynamic SendToWashStyleList(int companyId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@LinkingUint", companyId));
                DataTable dt = GetDataTable("SendToWashStyleList_sp", aParameters, true);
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


        public dynamic SendToWashStyleSizeList(int companyId, int poId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@poId", poId));
                aParameters.Add(new SqlParameter("@LinkingFactory", companyId));
                DataTable dt = GetDataTable("SendToWashSizeBlance_sp", aParameters, true);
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

        public dynamic DailySendToLinkingReport(int fromFactory, int toFactory, DateTime sendDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FromCompanyId", fromFactory));
                aParameters.Add(new SqlParameter("@LinkingUintId", toFactory));
                aParameters.Add(new SqlParameter("@SendDate", sendDate));
                DataTable dt = GetDataTable("SendToLinkingReport_sp", aParameters, true);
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
        public dynamic SaveSendToWashProduction(SendToWashMaster entity)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@SendDate", entity.SendDate));
                aParameters.Add(new SqlParameter("@FromFactory", entity.FromFactory));
                aParameters.Add(new SqlParameter("@ToFactory", entity.ToFactory)); 
                aParameters.Add(new SqlParameter("@ThroughPerson", entity.ThroughPerson));
                aParameters.Add(new SqlParameter("@CreateBy", entity.CreateBy));
                aParameters.Add(new SqlParameter("@Remarks", entity.Remarks));
                aParameters.Add(new SqlParameter("@SendToWashDetails", ListToDatatable.ToDataTable(entity.SendToWashDetailsList)));
                aParameters.Add(new SqlParameter("@SendToWashSizeDetails", ListToDatatable.ToDataTable(entity.SendToWashSizeSubDetailsList)));

                var data = GetDataTable("SaveSendToWash_sp", aParameters, true);
                return data;
            }
            catch (Exception ex)
            {

                throw new ArgumentException("", ex);
            }
            finally
            {
                SqlConnectionClose();
            }
        }



        public dynamic SaveSendToWashProductionList(int fromFactory, DateTime? sendDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@LinkingUnit", fromFactory));
                aParameters.Add(new SqlParameter("@SendDate", sendDate));
                var data = GetDataTable("SendToWashList_sp", aParameters, true);
                return data;
            }
            catch (Exception ex)
            {

                throw new ArgumentException("", ex);
            }
            finally
            {
                SqlConnectionClose();
            }
        }

        public dynamic SendToWashDetailsById(int washId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@SendToWashMasterId", washId));
                var data = GetDataTable("SendToWashDetails_s", aParameters, true);
                return data;
            }
            catch (Exception ex)
            {

                throw new ArgumentException("", ex);
            }
            finally
            {
                SqlConnectionClose();
            }
        }

        public dynamic SendToWashProductionListDetails(int washId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@WashCode", washId));
                var data = GetDataTable("SendTowashDetailsByWashCode_sp", aParameters, true);
                return data;
            }
            catch (Exception ex)
            {

                throw new ArgumentException("", ex);
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic DailySendToWashReport(DateTime sendDate, int Factory = 0)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@SendDate", sendDate));
                aParameters.Add(new SqlParameter("@FactoryId", Factory));
                DataTable dt = GetDataTable("DailySendToWashList_sp", aParameters, true);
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
