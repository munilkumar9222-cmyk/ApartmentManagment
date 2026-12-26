using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentManagement.Business.middlewere
{
    public class LogService
    {
        private readonly RequestDelegate _log;

        public LogService(RequestDelegate log)
        {

            _log = log;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine("Request received");

            await _log(context);

            Console.WriteLine("Response completed");
        }

    }
}
