using Common.Exeptions;
using Common.Utilities;
using DAL.Repository;
using DAL.Repository.Basic;
using Entities.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace FoodVendingMachine.Controller.Basic
{

    public class UserController : Base.ApiControllerBase<User>
    {
        private readonly IJWTService jWTService;


        public UserController(IRepository<User> userRepository, IJWTService jWTService) : base(userRepository)
        {

            this.jWTService = jWTService;

        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<string> Token(string userName, string password, CancellationToken cancellationToken)
        {


            var user = await ((UserRepository)_repository).GetByUserAndPass(userName, password, cancellationToken);
            if (user == null)
                throw new BadRequestException("نام کاربری یا رمز عبور اشتباه است");

            var jwt = jWTService.Generate();
            return jwt;

        }

        //[Authorize(Roles = "user-get")]
        public override Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            return base.Get(cancellationToken);
        }

        //[Authorize(Roles = "user-get")]
        public override Task<IActionResult> GetByID(long id, CancellationToken cancellationToken)
        {
            return base.GetByID(id, cancellationToken);
        }

        //[Authorize(Roles = "user-create")]
        public override Task<IActionResult> Create(User instance, CancellationToken cancellationToken)
        {
            return base.Create(instance, cancellationToken);
        }

        //[Authorize(Roles = "user-update")]
        public override Task<IActionResult> Update(User instance, long id, CancellationToken cancellationToken)
        {
            return base.Update(instance, id, cancellationToken);
        }

        //[Authorize(Roles = "user-delete")]
        public override Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
        {
            return base.Delete(id, cancellationToken);
        }



    }
}
