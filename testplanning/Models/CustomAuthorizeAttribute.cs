using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace testplanning.Models
{
   
        public class CustomAuthorizeAttribute : AuthorizeAttribute
        {
          //  Entities context = new Entities(); // my entity  
            private readonly string[] allowedroles;
            public CustomAuthorizeAttribute(params string[] roles)
            {
                this.allowedroles = roles;
            }
            protected override bool AuthorizeCore(HttpContextBase httpContext)
            {
                bool authorize = false;
                foreach (var role in allowedroles)
                {
                    var toto = httpContext.User.Identity.Name;
                  

                        authorize = false; /* return true if Entity has current user(active) with specific role */
               
                }
                return authorize;
            }
            protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
            {
                filterContext.Result = new HttpUnauthorizedResult();
            }
        }  
    
}