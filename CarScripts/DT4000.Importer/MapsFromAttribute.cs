using System;

namespace DT4000.Importer
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
        internal sealed class MapsFromAttribute : Attribute
    {
        public Type ProxyType { get; }

        public MapsFromAttribute(Type proxyType)
        {
            ProxyType = proxyType;
        }
    }
}
