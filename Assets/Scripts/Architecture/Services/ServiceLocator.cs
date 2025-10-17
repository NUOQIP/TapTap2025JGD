using System;
using System.Collections.Generic;

namespace CardCore.Architecture.Services
{
    /// <summary>
    /// 服务定位器，用于注册和获取全局服务
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();

        public static void Register<T>(T service)
        {
            var type = typeof(T);
            if (_services.ContainsKey(type))
            {
                _services[type] = service;
            }
            else
            {
                _services.Add(type, service);
            }
        }

        public static T Get<T>()
        {
            var type = typeof(T);
            if (!_services.TryGetValue(type, out var service))
            {
                throw new Exception($"Service of type {type.Name} not registered.");
            }
            return (T)service;
        }

        public static void Clear()
        {
            _services.Clear();
        }
    }
}
