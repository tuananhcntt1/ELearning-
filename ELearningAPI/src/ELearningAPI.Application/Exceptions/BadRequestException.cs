using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.Application.Exceptions
{
    public class BadRequestException : BaseException
    {
        public BadRequestException(string message, string code = "BAD_REQUEST")
            : base(message, code, 400) { }
    }
}
