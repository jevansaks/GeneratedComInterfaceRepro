// See https://aka.ms/new-console-template for more information
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace Repro
{
    [Guid("00000000-0000-0000-0000-000000000011"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown), GeneratedComInterface]
    public partial interface IBaseInterface
    {
        unsafe void BaseMethod(void* pBuffer);
    }

    [Guid("00000000-0000-0000-0000-000000000012"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown), GeneratedComInterface]
    public partial interface IDerivedInterface : IBaseInterface
    {
        void DerivedMethod();
    }

    //[Guid("00000000-0000-0000-0000-000000000013"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown), GeneratedComInterface]
    //public partial interface ISizeParamIndexProblem
    //{
    //    unsafe void SizeParamIndex([Out][MarshalAs(UnmanagedType.I4, SizeParamIndex = 1)] int[] elements, out uint size);
    //}
}