using AutoMapper;
using CCL.Importer;
using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace DT4000.Importer
{
    // https://github.com/derail-valley-modding/custom-car-loader/blob/master/CCL.Importer/Mapper.cs

    internal static class ComponentMapper
    {
        private static readonly MethodInfo AddMappingMethod =
            typeof (ComponentMapper).GetMethod(
                nameof(AddMapping),
                BindingFlags.Static | BindingFlags.NonPublic
            )!;

        private static bool _registered;

        public static void Register(params Assembly[] assemblies)
        {
            if (_registered)
            {
                throw new InvalidOperationException("Components mappings have already been registered");
            }

            Main.DebugLog("Looking for components to map");
            var mappings = assemblies
                .SelectMany(GetLoadableTypes)
                .Select(t => new
                {
                    RuntimeType = t,
                    Attribute = t.GetCustomAttribute<MapsFromAttribute>()
                })
                .Where(x => x.Attribute != null)
                .Select(x => new
                {
                    x.RuntimeType,
                    ProxyType = x.Attribute!.ProxyType
                })
                .ToList();

            if (!mappings.Any())
            {
                Main.DebugLog("No custom components found, no mappings happened");
                _registered = true;
                return;
            }

            foreach (var mapping in mappings)
            {
                if (!typeof(MonoBehaviour).IsAssignableFrom(mapping.ProxyType)
                    || !typeof(MonoBehaviour).IsAssignableFrom(mapping.RuntimeType))
                {
                    throw new InvalidOperationException(
                        $"Invalid component mapping {mapping.ProxyType.FullName} -> {mapping.RuntimeType.FullName}"
                    );
                }

                Main.DebugLog($"Discovered {mapping.ProxyType.FullName} -> {mapping.RuntimeType.FullName}");
            }

            var cacheField = AccessTools.Field(
                    typeof(CCL.Importer.Mapper),
                    "s_configCache"
            )!;

            var cache = (IList)cacheField.GetValue(null)!;
            int prevCount = cache.Count;

            Main.DebugLog("Building mapper...");
            var config = new MapperConfiguration(cfg =>
            {
                cfg.ShouldMapField = field => field.IsPublic;

                foreach (var map in mappings)
                {
                    AddMappingMethod.MakeGenericMethod(
                        map.ProxyType,
                        map.RuntimeType
                    ).Invoke(null, [cfg]);
                }
            });

            IMapper customMapper = config.CreateMapper();

            for (int i = prevCount; i < cache.Count; i++)
            {
                object cacheConfig = cache[i];

                FieldInfo mapperField = AccessTools.Field(
                    cacheConfig.GetType(), "_mapper"
                )!;

                mapperField.SetValue(cacheConfig, customMapper);
            }

            int registeredCount = cache.Count - prevCount;
            if (registeredCount != mappings.Count)
            {
                throw new InvalidOperationException($"Expected {mappings.Count} cache registrations but found {registeredCount}");
            }

            _registered = true;
            Main.DebugLog($"{registeredCount} mappings registered");
        }

        private static void AddMapping<TSource, TDestination>(IMapperConfigurationExpression cfg) 
            where TSource : MonoBehaviour 
            where TDestination : MonoBehaviour
        {
            cfg.CreateMap<TSource, TDestination>().AutoCacheAndMap();
        }

        private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException x)
            {
                return x.Types.Where(type => type != null)!;
            }
        }
    }
}
