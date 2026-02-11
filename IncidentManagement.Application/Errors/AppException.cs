using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Application.Errors;

public class AppException : Exception
{
    public AppErrorCode Code { get; }

    public AppException(string message, AppErrorCode code)
        : base(message)
    {
        Code = code;
    }
}
