using KnittingsProduction.Models;
using KnittingsProduction.SecureDataClass;
using KnittingsProduction.Substructure.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class BOMController : BaseController
    {
        private readonly CodeDbSet _context;

        private BOMDAL _bomDAL = new BOMDAL();
        private CommonDAL _commonDAL = new CommonDAL();
        public BOMController(IUnitOfWork uow, CodeDbSet context)
        {
            Uow = uow;
            _context = context;
        }


        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> SaveBOMHistory([FromBody] BOMCheckInfo entity)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                entity.CreateBy = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));

                var result = await _bomDAL.SaveBOMCheck(entity);

                return Ok(result);
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }
        }
    }
}
