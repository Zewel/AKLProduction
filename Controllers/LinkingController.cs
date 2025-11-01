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

namespace KnittingsProduction.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class LinkingController : BaseController
    {
        private readonly CodeDbSet _context;
        private KnnitProductionDAL _knnitProduction = new KnnitProductionDAL();
        private LinkingDAL _Linking = new LinkingDAL();
        public LinkingController(IUnitOfWork uow, CodeDbSet context)
        {
            Uow = uow;
            _context = context;
        }


        [HttpPost]
        [Route("[action]")]
        public async Task<dynamic> SaveStyleBullelin([FromBody] LinkingOperationBulletin aLinkingOperationBulletin)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                var result = 0;
                if (aLinkingOperationBulletin.LinkingOperationId == 0)
                {
                    aLinkingOperationBulletin.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                    aLinkingOperationBulletin.CreateDate = DateTime.Now;
                    result = await Uow.TblLinkingOperationBulletinRepository.Add(aLinkingOperationBulletin);
                }
                else
                {
                    
                    aLinkingOperationBulletin.UpdateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                    aLinkingOperationBulletin.UpdateDate = DateTime.Now;
                    result = await Uow.TblLinkingOperationBulletinRepository.Update(aLinkingOperationBulletin);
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
        [Route("[action]")]
        public DataTable GetLinkingList()
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _Linking.GetLinkingList( companyId);
            return res;
        }


        [HttpGet]
        [Route("[action]")]
        public DataTable GetLinkingStyleList()
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _Linking.GetLinkingStyleList(companyId);
            return res;
        }



        [HttpPost]
        [Route("[action]")]
        public async  Task<dynamic> SaveSendToLink([FromBody] SendToLinkMaster sendToLinkMaster)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                DateTime oDate = DateTime.Now;
                sendToLinkMaster.CreateDate = DateTime.Now;
                sendToLinkMaster.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                sendToLinkMaster.CompanyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
                sendToLinkMaster.StyleId = sendToLinkMaster.SendToLinkDetailsList.FirstOrDefault().StyleId;
                sendToLinkMaster.PoCode = sendToLinkMaster.SendToLinkDetailsList.FirstOrDefault().PoId;
                var TotalCount = Convert.ToInt32(_context.SendToLinkMasters.Where(x => x.CreateDate.Value.Date == oDate.Date && x.CompanyId == sendToLinkMaster.CompanyId).Count()) + 1;
                var issueCardNo = "STL-" + sendToLinkMaster.LinkingUnit + "" + Convert.ToDateTime(sendToLinkMaster.CreateDate).Year + "" + Convert.ToDateTime(sendToLinkMaster.CreateDate).ToString("MM") + "" + Convert.ToDateTime(sendToLinkMaster.CreateDate).ToString("dd") + "" + TotalCount;
                sendToLinkMaster.SendToLinkingCode = issueCardNo;
                var result =  _Linking.SaveSendToLink(sendToLinkMaster);
                return await Task.FromResult( result);
            }
            else
            {
                //  return Response.Redirect("/UserInfoes");
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }


        [HttpPost]
        [Route("[action]")]
        public dynamic SaveLinkingLineAllocate([FromBody] DailyLinkingLineAllocation dailyLinkingLineAllocation)
        {
            try
            {
                var result = false;
                if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
                {
                    dailyLinkingLineAllocation.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                    
                    if (dailyLinkingLineAllocation.LineStyleManPowerId == 0)
                    {

                        result = _Linking.SaveLinkingLineAllocate(dailyLinkingLineAllocation);
                    }
                    else
                    {
                        
                        dailyLinkingLineAllocation.UpdateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                        dailyLinkingLineAllocation.UpdateDate = DateTime.Now;

                        result = _Linking.SaveLinkingLineAllocate(dailyLinkingLineAllocation);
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
        [Route("[action]/{linkingDate:DateTime}")]
        public DataTable GetDailyLinkingStyle(DateTime linkingDate)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _Linking.GetDailyLinkingList(companyId, linkingDate);
            return res;
        }


        [HttpGet]
        [Route("[action]/{styleId:Int}")]
        public DataTable GetDailyLinkingPo(int styleId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _Linking.GetDailyLinkingPoList(styleId, companyId);
            return res;
        }



        [HttpPost]
        [Route("[action]")]
        public dynamic SaveLinkingProduction([FromBody] DailyLinkingProductionMaster dailyLinkingProductionMaster)
         {
            try
            {
                var result = false;
                if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
                {
                   
                    if (dailyLinkingProductionMaster.LinkingLineProductionMasterId == 0)
                    {
                        dailyLinkingProductionMaster.StyleId = dailyLinkingProductionMaster.DailyLinkingProductionDetailsList.Select(x => x.StyleId).FirstOrDefault();
                        dailyLinkingProductionMaster.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                        dailyLinkingProductionMaster.CreateDate = DateTime.Now;

                        result = _Linking.SaveLinkingProduction(dailyLinkingProductionMaster);
                    }
                    else
                    {

                        dailyLinkingProductionMaster.UpdateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                        dailyLinkingProductionMaster.UpdateDate = DateTime.Now;

                        result = _Linking.SaveLinkingProduction(dailyLinkingProductionMaster);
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
        [Route("[action]")]
        public DataTable GetDailyLinkingAllList()
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _Linking.GetDailyLinkingAllList(companyId);
            return res;
        }


        [HttpGet]
        [Route("[action]/{styleId:Int}")]
        public DataTable PreviousStyleLinkingSMV(int styleId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _Linking.PreviousStyleLinkingSMV(companyId,styleId);
            return res;
        }

        [HttpGet]
        [Route("[action]")]
        public DataTable SendToWashStyleList()
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _Linking.SendToWashStyleList(companyId);
            return res;
        }

        [HttpPost]
        [Route("[action]")]
        public dynamic SaveSendToWash([FromBody] SendToWashMaster entity)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                entity.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
                var result = _Linking.SaveSendToWashProduction(entity);
                return result;
            }
            else
            {
                //  return Response.Redirect("/UserInfoes");
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
    }
}
