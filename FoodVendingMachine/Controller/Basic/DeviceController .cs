using Common.Exeptions;
using Common.Utilities;
using DAL.Repository;
using DAL.Repository.Basic;
using Entities.Basic;
using Entities.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace FoodVendingMachine.Controller.Basic
{

    public class DeviceController : Base.ApiControllerBase<Device>
    {

        public DeviceController(IRepository<Device> repository) : base(repository)
        {


        }


        [HttpPut]
        [Route("edit/[action]")]
        public async Task<IActionResult> UpdateDevice(Device device , CancellationToken cancellationToken)
        {
            await ((DeviceRepository)_repository).UpdateWithCode(device , cancellationToken);
            return Ok();
        }


    }
}
