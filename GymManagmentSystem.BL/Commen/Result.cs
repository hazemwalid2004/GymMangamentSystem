using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.BLL.Commen
{
    public sealed record  Result(bool Sucess , string? Error = null,ResultKind Kind=ResultKind.Ok)    
    {
        public static Result Ok()=>new(true);
        public static Result Fail(string error,ResultKind kind =ResultKind.Conflict)=>new(false,error,kind);
        public static Result NotFound (string error ="NotFound")=> new (false,error,ResultKind.NotFound);
        public static Result Validation(string error) => new(false, error, ResultKind.ValidationFailed);
    }
    public sealed record Result<T>( bool Success,T? Value, string? Error = null, ResultKind Kind = ResultKind.Ok)
    {
        public static Result<T>OK(T value)=>new (true,value);
        public static Result<T> Fail (string Error,ResultKind kind = ResultKind.Conflict)
            =>new (false,default,Error,kind);
        public static Result<T> NotFound(string error = "Not Found")
            =>new (false,default,error,ResultKind.NotFound);
    }
    public enum ResultKind
    {
        Ok,
        NotFound,
        Conflict,
        ValidationFailed ,
        Forbidden
    }
}
