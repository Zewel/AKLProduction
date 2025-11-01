using KnittingsProduction.Models;
using KnittingsProduction.SecureDataClass;
using KnittingsProduction.Substructure.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity.Core.Objects;

namespace KnittingsProduction.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class KnnitProductionController : BaseController
    {
        private readonly CodeDbSet _context;

        private KnnitProductionDAL _knnitProduction = new KnnitProductionDAL();
        private CommonDAL _commonDAL = new CommonDAL();
        public KnnitProductionController(IUnitOfWork uow, CodeDbSet context)
        {
            Uow = uow;
            _context = context;
        }
        [HttpGet]
        [Route("[action]")]
        public DataTable GetAllKnnitOperator()
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetAllKnnitOperator(companyId);

            return res;
        }
        [HttpGet]
        [Route("[action]")]
        public DataTable GetAllMachineList()
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetMachineList(companyId);

            return res;
        }
        [HttpGet]
        [Route("[action]")]
        public DataTable GetSizeList()
        {
            var res = _knnitProduction.GetSizeList();

            return res;
        }
        [HttpGet]
        [Route("[action]/{knnitProductionDate:DateTime}")]
        public DataTable GetAllKnnitStyle(DateTime knnitProductionDate)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetAllKnnitStyle(companyId, knnitProductionDate);

            return res;
        }
        [HttpGet]
        [Route("[action]/{styleId:int}")]
        public DataTable GetAllKnnitPo(int styleId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetAllKnnitPo(styleId, companyId);
            return res;
        }
        [HttpGet]
        [Route("[action]/{styleId:int}/{yearId:int}")]
        public DataTable GetAllKnnitPoFSizeSet(int styleId, int yearId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetAllKnnitPoFSizeSet(styleId,companyId, yearId);
            return res;
        }
        [HttpGet]
        [Route("[action]")]
        public DataTable GetAllProductionList()
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetAllProductionList(companyId);

            return res;
        }
        [HttpPost]
        [Route("[action]")]
        public async Task<dynamic> SaveKnnitProduction([FromBody] KnittProduction aproduction)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                var result = 0;
                if (aproduction.KnnitProductionId == 0)
                {
                    aproduction.PoId = _context.PlanningSlotDetails.Where(x => x.PlanningSlotDetailsId == aproduction.PlanningSlotDetailsId).Select(x => x.POCod).FirstOrDefault();

                    aproduction.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                    aproduction.CreateDate = DateTime.Now;
                    result = await Uow.TblKnittProductionRepository.Add(aproduction);
                }
                else
                {
                    aproduction.PoId = _context.PlanningSlotDetails.Where(x => x.PlanningSlotDetailsId == aproduction.PlanningSlotDetailsId).Select(x => x.POCod).FirstOrDefault();

                    aproduction.UpdateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                    aproduction.UpdateDate = DateTime.Now;
                    aproduction.ZoneId = 0;
                    aproduction.IsReceived = true;
                    result = await Uow.TblKnittProductionRepository.Update(aproduction);
                }
                return result;
            }
            else
            {
                //  return Response.Redirect("/UserInfoes");
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        [HttpPost]
        [Route("[action]")]
        public async Task<dynamic> SaveProductionSizeSet([FromBody] ProductionSizeSet aproductionSize)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                var result = 0;
                if (aproductionSize.SizeSetId == 0)
                {
                    var poCode = _context.PlanningSlotDetails.Where(x => x.PlanningSlotDetailsId == aproductionSize.PlanningSlotDetailsId).Select(x => x.POCod).FirstOrDefault();
                    aproductionSize.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                    aproductionSize.CreateDate = DateTime.Now;
                    aproductionSize.PoCode = poCode;
                    result = await Uow.TblProductionSizeSet.Add(aproductionSize);
                }
                else
                {
                    var poCode = _context.PlanningSlotDetails.Where(x => x.PlanningSlotDetailsId == aproductionSize.PlanningSlotDetailsId).Select(x => x.POCod).FirstOrDefault();
                    aproductionSize.PoCode = poCode;
                    aproductionSize.UpdateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                    aproductionSize.UpdateDate = DateTime.Now;
                    result = await Uow.TblProductionSizeSet.Update(aproductionSize);
                }
                return result;
            }
            else
            {
                //  return Response.Redirect("/UserInfoes");
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }


        [HttpGet]
        [Route("[action]/{poCode:int}")]
        public DataTable GetPoWiseSizeSetList(int poCode)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetPoWiseSizeSetList(poCode, companyId);
            return res;
        }
        [HttpGet]
        [Route("[action]/{planningSlotDetailsId:int}")]
        public DataTable GetPoWiseSizeSetQty(int planningSlotDetailsId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetPoWiseSizeSetQty(planningSlotDetailsId);
            return res;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<dynamic> SaveKnnitIssue([FromBody] KnittProduction aproduction)
        {
            try
            {
                if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
                {

                    var result = 0;
                    var TotalCount = Convert.ToInt32(_context.KnittProductions.Where(x => x.IssueDate == aproduction.IssueDate && x.CompanyId == aproduction.CompanyId).Count()) + 1;
                    var issueCardNo ="TC-"+ aproduction.IssueDate.Year + "" + aproduction.CompanyId + "" + aproduction.IssueDate.ToString("MM") + "" + aproduction.IssueDate.ToString("dd") + "" + TotalCount;
                    if (aproduction.KnnitProductionId == 0)
                    {
                        aproduction.PoId = _context.PlanningSlotDetails.Where(x => x.PlanningSlotDetailsId == aproduction.PlanningSlotDetailsId).Select(x => x.POCod).FirstOrDefault();
                        aproduction.IssueCardNo = issueCardNo;
                        aproduction.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                        aproduction.CreateDate = DateTime.Now;
                        await Uow.TblKnittProductionRepository.Add(aproduction);
                        result = aproduction.KnnitProductionId;
                    }
                    else
                    {
                        aproduction.PoId = _context.PlanningSlotDetails.Where(x => x.PlanningSlotDetailsId == aproduction.PlanningSlotDetailsId).Select(x => x.POCod).FirstOrDefault();
                        aproduction.UpdateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                        aproduction.UpdateDate = DateTime.Now;
                        aproduction.ZoneId = 0;
                        await Uow.TblKnittProductionRepository.Update(aproduction);
                        result = aproduction.KnnitProductionId;
                    }
                    return result;
                }
                else
                {
                    //  return Response.Redirect("/UserInfoes");
                    return 3;
                }
            }
            catch (Exception e)
            {
                var ex = e;

                throw ex;
            }


        }

        [HttpGet]
        [Route("[action]/{slotDetailsId:int}/{sizeId:int}/{knittPart:int}")]
        public DataTable GetPoWiseRemSizeSetQty(int slotDetailsId, int sizeId, int knittPart = 0)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetPoWiseRemSizeSetQty(slotDetailsId, sizeId, knittPart);
            return res;
        }
        [HttpGet]
        [Route("[action]/{tcCode}")]
        public DataTable GetIssueData(string tcCode)

        {
            var res = _knnitProduction.GetIssueData(tcCode);
            return res;
        }
        [HttpGet]
        [Route("[action]/{styleId:int}/{poId:int}")]
        public DataTable GetCumilativeKnittData(int styleId, int poId = 0)

        {
            var res = _knnitProduction.GetQumilativeKnittList(styleId, poId);
            return res;
        }



        [HttpPost]
        [Route("[action]")]
      
        public async Task<dynamic> SaveSendToLinking([FromBody] SendToLinkMaster sendToLinkMaster)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                var result = 0;

                if (sendToLinkMaster.SendToLinkingMasterId == 0)
                {
                    sendToLinkMaster.StyleId = sendToLinkMaster.SendToLinkDetailsList.FirstOrDefault().StyleId;
                    sendToLinkMaster.PoCode = sendToLinkMaster.SendToLinkDetailsList.FirstOrDefault().PoId;
                   sendToLinkMaster.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                    sendToLinkMaster.CreateDate = DateTime.Now;
                    sendToLinkMaster.CompanyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
                    
                    DateTime oDate = DateTime.Now;
                   
                    var TotalCount = Convert.ToInt32(_context.SendToLinkMasters.Where(x => x.CreateDate.Value.Date == oDate.Date && x.CompanyId == sendToLinkMaster.CompanyId).Count()) + 1;
                    var issueCardNo = "STL-"  + sendToLinkMaster.LinkingUnit +""+ Convert.ToDateTime(sendToLinkMaster.CreateDate).Year + "" + Convert.ToDateTime( sendToLinkMaster.CreateDate).ToString("MM") + "" + Convert.ToDateTime( sendToLinkMaster.CreateDate).ToString("dd") + "" + TotalCount;
                    sendToLinkMaster.SendToLinkingCode = issueCardNo;
                    await Uow.TblSendToLinkMasterRepository.Add(sendToLinkMaster);

                    foreach (var item in sendToLinkMaster.SendToLinkDetailsList)
                    {
                        item.SendToLinkingMasterId = sendToLinkMaster.SendToLinkingMasterId;
                        await Uow.TblSendToLinkDetailsRepository.Add(item);
                        string StoredProc = "exec UpdateProductionFSendToLink_sp " + "@KnnitProductionId= '" + item.KnnitProductionId + "'";
                       await _context.KnittProductions.FromSqlRaw(StoredProc).ToListAsync();
                    }
                    result = 1;
                }
                else
                {
                    result = 2;
                }
                return result;

            }
            else
            {
                //  return Response.Redirect("/UserInfoes");
                return 3;
            }

        }



        [HttpGet]
        [Route("[action]/{styleId:int}")]
        public DataTable GetAllStylePo(int styleId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetAllKnnitPo(styleId, companyId);
            return res;
        }



        [HttpGet]
        [Route("[action]/{factoryId:int}/{productionDate:DateTime}")]
        public DataTable GetAllProductionDateWise(int factoryId, DateTime productionDate)
        {
            //int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetAllProductionDateWise(factoryId, productionDate);
            return res;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<dynamic> SaveStyleYarnLot([FromBody] YarnLot aproductionYarn)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                var result = 0;
                if (aproductionYarn.YarnLotId == 0)
                {
                    var findData = _context.YarnLots.Where(x => x.LotName == aproductionYarn.LotName && x.StyleId == aproductionYarn.StyleId).ToList();
                    if (findData.Count() > 0)
                    {
                        result = 4;
                    }
                    else
                    {
                        aproductionYarn.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                        aproductionYarn.CreateDate = DateTime.Now;
                        result = await Uow.TblYarnLotRepository.Add(aproductionYarn);
                    }
                }
                else
                {
                    try
                    {
                        var findData = _context.YarnLots.Where(x => x.LotName == aproductionYarn.LotName && x.StyleId == aproductionYarn.StyleId && x.YarnLotId != aproductionYarn.YarnLotId).ToList();

                        if (findData.Count > 0)
                        {
                            result = 4;
                        }
                        else
                        {
                            aproductionYarn.UpdateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                            aproductionYarn.UpdateDate = DateTime.Now;
                            result = await Uow.TblYarnLotRepository.Update(aproductionYarn);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new ArgumentException("", ex);
                    }

                }
                return result;
            }
            else
            {
                //  return Response.Redirect("/UserInfoes");
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        [HttpGet]
        [Route("[action]/{styleId:int}")]
        public DataTable GetAllLotNo(int styleId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetAllStyleLot(styleId);
            return res;
        }
        [HttpGet]
        [Route("[action]/{FactoryId:int}/{styleId}")]
        public DataTable GetLotWiseSummary(int FactoryId, string styleId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetLotWiseSummary(FactoryId, styleId);
            return res;
        }
        [HttpGet]
        [Route("[action]/{FactoryId:int}/{styleId}")]
        public DataTable GetSizeWiseSummary(int FactoryId, string styleId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetSizeWiseSummary(FactoryId, styleId);
            return res;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<dynamic> SaveStyleOperationPart([FromBody] StyleOperationPart aStyleOperationPart)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                var result = 0;
                if (aStyleOperationPart.StyleOpId == 0)
                {

                    var findData = _context.StyleOperationParts.Where(x => x.StyleId == aStyleOperationPart.StyleId && x.KntOperationId == aStyleOperationPart.KntOperationId && x.FactoryId == aStyleOperationPart.FactoryId).ToList();
                    if (findData.Count() > 0)
                    {
                        result = 4;
                    }
                    else
                    {
                        aStyleOperationPart.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                        aStyleOperationPart.CreateDate = DateTime.Now;
                        result = await Uow.TblStyleOperationPartRepository.Add(aStyleOperationPart);
                    }
                }
                else
                {
                    
                        aStyleOperationPart.UpdateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                        aStyleOperationPart.UpdateDate = DateTime.Now;
                        result = await Uow.TblStyleOperationPartRepository.Update(aStyleOperationPart);
                    
                }
                return result;
            }
            else
            {
                //  return Response.Redirect("/UserInfoes");
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        [HttpGet]
        [Route("[action]/{styleId:int}/{factoryId:int}")]
        public dynamic KntOpStyleValidation(int styleId, int factoryId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var item = _context.StyleOperationParts.Where(x => x.StyleId == styleId && x.FactoryId == factoryId && x.CountOn == true).FirstOrDefault();

            return item;
        }


        [HttpGet]
        [Route("[action]/{planSDId:int}/{factoryId:int}")]
        public DataTable GetAllStylePFKn(int planSDId, int factoryId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetAllOFKn(planSDId, factoryId);
            return res;
        }
        [HttpGet]
        [Route("[action]/{planSDId:int}/{factoryId:int}/{knOpId:int}")]
        public DataTable GetStylePFKnCount(int planSDId, int factoryId, int knOpId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.GetStyleOFKnCount(planSDId, factoryId, knOpId);
            return res;
        }
        [HttpGet]
        [Route("[action]/{machineId:int}")]
        public DataTable GetMachineIssueCardCount(int machineId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _commonDAL.GetIssueCardCount(companyId, machineId);
            return res;
        }
        [HttpGet]
        [Route("[action]/{planningSlotDId:int}")]
        public DataTable GetPoWiseRunningMachine(int planningSlotDId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _knnitProduction.PoWiseRunningMachine(planningSlotDId, companyId);
            return res;
        }

        [HttpGet]
        [Route("[action]/{factoryId:int}/{OpId}/{OpName}")]
        public dynamic AddOperator(int factoryId, string OpId, string OpName)
        {

            var res = _knnitProduction.AddOperator(factoryId,OpId, OpName);
            return res;
        }


        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> SaveStyleRunnSMV([FromBody] RunningSMV entity)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                 
                
                        entity.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                var result = await _knnitProduction.AddStyleRunnSMV(entity);
                   
                return Ok( result);
            }
            else
            {
                //  return Response.Redirect("/UserInfoes");
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }


        

    }
}
