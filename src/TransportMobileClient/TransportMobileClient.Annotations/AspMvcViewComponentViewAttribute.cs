using System;

namespace TransportMobileClient.Annotations;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter)]
public sealed class AspMvcViewComponentViewAttribute : Attribute
{
}
