using Common;
using DAL;
using DAL.Repository.Basic;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class JWTService : IJWTService
    {

        public string Generate()
        {

            var secretKey = Encoding.UTF8.GetBytes("FoodVendingMachine  _SECERET_KEY($)()#");
            var signingCredentials = new SigningCredentials(new SymmetricSecurityKey(secretKey), SecurityAlgorithms.HmacSha256Signature);

            var encryptionKey = Encoding.UTF8.GetBytes("($) _ENCRYPT_KEY");
            var encryptionCredentials = new EncryptingCredentials(new SymmetricSecurityKey(encryptionKey), SecurityAlgorithms.Aes128KW, SecurityAlgorithms.Aes128CbcHmacSha256);

            
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = "MyWebsite",
                Audience = "Parskhodro",
                IssuedAt = DateTime.Now,
                Expires = DateTime.Now.AddMinutes(10),
                SigningCredentials = signingCredentials,
                EncryptingCredentials = encryptionCredentials,
                Subject = new ClaimsIdentity()
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(descriptor);
            var jwt = tokenHandler.WriteToken(securityToken);

            return jwt;

            
        }


    }
}
