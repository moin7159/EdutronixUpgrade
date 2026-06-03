using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Repositry.Interface.Admin;
using Microsoft.AspNetCore.Mvc;

namespace Edutronix.Controllers.Admin
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    //[Authorize(Roles = "ADMIN")]
    public class VRAdminController : ControllerBase
    {
        private readonly IVRAdmin _VRadmin;
        protected APIResponse _response;
        protected DataReturn _data;

        public VRAdminController(IVRAdmin VRadmin)
        {
            _VRadmin = VRadmin;
            _response = new();
            _data = new();
        }
    }
}
