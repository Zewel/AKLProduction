using SweaterDataAccessClass;
using KnittingsProduction.Models;
using KnittingsProduction.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.SecureDataClass
{
    public class CreateSlotDAL : DataAccessLayer
    {
        public dynamic StartDateEndDate(int yearId, int factoryId, int brandId, int guageId, int leadTime)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@YearId", yearId));
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                aParameters.Add(new SqlParameter("@BrandId", brandId));
                aParameters.Add(new SqlParameter("@GaugeId", guageId));
                aParameters.Add(new SqlParameter("@LeadTime", leadTime));

                DataTable dt = GetDataTable("GetStartEndDate_sp", aParameters, true);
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
       
        public dynamic SlotList(int yearId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@YearId", yearId));
                DataSet dt = GetDataSet("PlanningSlotList_sp", aParameters, true);
                DataTable factoryList = dt.Tables[0];
                DataTable aTable =dt.Tables[1];
                List<FactoryListView> factoryListViews = DataTableToList.ToListof<FactoryListView>(factoryList);
                PlaneSlotView aVeiw = new PlaneSlotView();
                IEnumerable<PlaneSlotView> aPlaneSlotList= DataTableToList.ToListof<PlaneSlotView>(aTable);
                var result= aPlaneSlotList.Select(i => new { i.PlaneSlotMasterId }).Distinct().ToList();
                List<PlanningSlotMasterView> distPlaneSlotMasterView = new List<PlanningSlotMasterView>();
                List<PlanningSlotDetailsView> planningSlotDetailsViews = new List<PlanningSlotDetailsView>();
                foreach(var data in aPlaneSlotList)
                {
                    PlanningSlotDetailsView planningSlotDetail = new PlanningSlotDetailsView();
                    if (data.PlanningSlotDetailsId > 0)
                    {
                        planningSlotDetail.PlanningSlotDetailsId = data.PlanningSlotDetailsId;
                        planningSlotDetail.PlaneMasterId = data.PlaneMasterId;
                        planningSlotDetail.POCod = data.POCod;
                        planningSlotDetail.PONo = data.PONo;
                        planningSlotDetail.PoQty = data.PoQty;
                        planningSlotDetail.stylecode = data.stylecode;
                        planningSlotDetail.StyleNumber = data.StyleNumber;
                        planningSlotDetail.SmvKn = data.SmvKn;
                        planningSlotDetail.RequiredMachine = data.RequiredMachine;
                        planningSlotDetail.Remarks = data.Remarks;
                        planningSlotDetail.TrialDate = data.TrialDate;
                        planningSlotDetailsViews.Add(planningSlotDetail);
                    }
                }

                foreach(var item in result)
                {
                    PlanningSlotMasterView planningSlotMasterView = new PlanningSlotMasterView();
                    var re = aPlaneSlotList.Where(i => i.PlaneSlotMasterId == item.PlaneSlotMasterId).Select(i => i).FirstOrDefault();
                    planningSlotMasterView.PlaneSlotMasterId = re.PlaneSlotMasterId;
                    planningSlotMasterView.YearId = re.YearId;
                    planningSlotMasterView.YearName = re.YearName;
                    planningSlotMasterView.FactoryId = re.FactoryId;
                    planningSlotMasterView.ShortForm = re.ShortForm;
                    planningSlotMasterView.BrandId = re.BrandId;
                    planningSlotMasterView.McnType = re.McnType;
                    planningSlotMasterView.GaugeId = re.GaugeId;
                    planningSlotMasterView.GaugeDesc = re.GaugeDesc;
                    planningSlotMasterView.LeadTime = re.LeadTime;
                    planningSlotMasterView.NoOfMachine = re.NoOfMachine;
                    planningSlotMasterView.StartDate = re.StartDate;
                    planningSlotMasterView.EndDate = re.EndDate;
                    planningSlotMasterView.StageName = re.StageName;
                    planningSlotMasterView.SlotDetailsViews = planningSlotDetailsViews.Where(i => i.PlaneMasterId == item.PlaneSlotMasterId).ToList();
                    distPlaneSlotMasterView.Add(planningSlotMasterView);
                }

                var tuple = new Tuple<List<FactoryListView>, List<PlanningSlotMasterView>>(factoryListViews, distPlaneSlotMasterView);
                return tuple;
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
        public dynamic AllPoNO(int slotId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@SlotId", slotId));
                DataTable dt = GetDataTable("GetAllPOForPlanning", aParameters, true);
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
        public dynamic GetLastDateForPlanning(int yearId, int factoryId, int brandId, int guageId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@YearId", yearId));
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                aParameters.Add(new SqlParameter("@BrandId", brandId));
                aParameters.Add(new SqlParameter("@GaugeId", guageId));

                DataTable dt = GetDataTable("GetLastDateOfPlanning", aParameters, true);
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
        public dynamic CalculateLastDateForPlanning(DateTime firstDate, int leadTime)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FirstDate", firstDate));
                aParameters.Add(new SqlParameter("@LeadTime", leadTime));

                DataTable dt = GetDataTable("CalculateLastDate_sp", aParameters, true);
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


        public dynamic GetStyleInfo(int poId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@PoId", poId));
                DataTable dt = GetDataTable("GetStyleInfoByPoId", aParameters, true);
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
        public dynamic GetSlotDetailFCalCuMcn(int slotId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@SlotId", slotId));
                DataTable dt = GetDataTable("GetSlotDetailsFCalCuMcn", aParameters, true);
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
        public dynamic GetSlotDetail(int slotId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@SlotId", slotId));
                DataTable dt = GetDataTable("AllPoInSlot", aParameters, true);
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
        public dynamic GetSlotInfo(int slotId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@SlotId", slotId));
                DataTable dt = GetDataTable("GetSlotInfo_sp", aParameters, true);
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

       
        public dynamic GetAllPOBySlotId(string slotId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@SlotId", slotId));
                DataTable dt = GetDataTable("AllPoListBySlotId", aParameters, true);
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
        
        public dynamic DeletePO(int poId, int user)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@POID", poId));
                aParameters.Add(new SqlParameter("@User", user));
                bool dt = SaveData("DeletePo_sp", aParameters);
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

        public dynamic StartDateEndDateFCNS(int slotId, int newLeadTime)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@slotId", slotId));
                aParameters.Add(new SqlParameter("@newLeadTime", newLeadTime));
                DataTable dt = GetDataTable("GetStartEndDateFNewLeadTiem_sp", aParameters, true);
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

      

        public dynamic DeleteAllSlot(string slotId,int userId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@SlotList", slotId));
                aParameters.Add(new SqlParameter("@DeleteBy", userId));
                aParameters.Add(new SqlParameter("@DeleteDate", DateTime.Now));
                var dt = SaveData("DeleteAllSlot_sp", aParameters, true);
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


        public dynamic SwappingPo(int destinationSltNo, int swapPoCod, int numberOfMainSlot )
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@destinationSltNo", destinationSltNo));
                aParameters.Add(new SqlParameter("@swapPoCod", swapPoCod));
                aParameters.Add(new SqlParameter("@numberOfMainSlot", numberOfMainSlot));
                DataTable dt = GetDataTable("SwappingPo_sp", aParameters, true);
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
