#region Apache License Version 2.0
/*----------------------------------------------------------------

Copyright 2025 Suzhou Senparc Network Technology Co.,Ltd.

Licensed under the Apache License, Version 2.0 (the "License"); you may not use this file
except in compliance with the License. You may obtain a copy of the License at

http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software distributed under the
License is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND,
either express or implied. See the License for the specific language governing permissions
and limitations under the License.

Detail: https://github.com/JeffreySu/WeiXinMPSDK/blob/master/license.md

----------------------------------------------------------------*/
#endregion Apache License Version 2.0

/*----------------------------------------------------------------
    Copyright (C) 2025 Senparc
    
    Filename: NewtonSoft.Json.Extensions.cs
    File description: System.Text.Json DOM extensions with legacy source migration entry points
    
    
    Creation identifier: Senparc - 20200212

    Modification identifier: Senparc - 20261218
    Modification description: v3.0.1 Restored legacy Newtonsoft.Json JObject extension signatures for compiled callers
    

----------------------------------------------------------------*/

using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
#if !NET10_0_OR_GREATER
using Newtonsoft.Json.Linq;
#endif

namespace Senparc.NeuChar.Extensions
{
    /// <summary>
    /// System.Text.Json DOM extensions.
    /// </summary>
    public static class SystemTextJsonExtensions
    {
        /// <summary>
        /// Gets a value from a JSON object.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="propertyName"></param>
        /// <param name="action"></param>
        /// <param name="stringComparison"></param>
        /// <returns></returns>
#if NET8_0_OR_GREATER
        [RequiresDynamicCode("JSON node conversion uses runtime type metadata. Use a JsonTypeInfo overload in Native AOT applications.")]
        [RequiresUnreferencedCode("JSON node conversion uses runtime type metadata. Preserve the target type when trimming.")]
#endif
        public static T TryGetValue<T>(this JsonObject obj, string propertyName, Action<JsonNode> action = null, StringComparison stringComparison = StringComparison.OrdinalIgnoreCase)
        {
            if (TryGetPropertyValue(obj, propertyName, stringComparison, out JsonNode value))
            {
                action?.Invoke(value);

                if (value == null)
                {
                    return default;
                }

                return value.Deserialize<T>(CreateSerializerOptions());
            }
            return default;
        }

        /// <summary>
        /// Gets a value of a specified type from a JSON object.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="propertyName"></param>
        /// <param name="action"></param>
        /// <param name="stringComparison"></param>
        /// <returns></returns>
#if NET8_0_OR_GREATER
        [RequiresDynamicCode("JSON node conversion uses runtime type metadata. Use a JsonTypeInfo overload in Native AOT applications.")]
        [RequiresUnreferencedCode("JSON node conversion uses runtime type metadata. Preserve the target type when trimming.")]
#endif
        public static object TryGetValue(this JsonObject obj, string propertyName, Type type, Action<JsonNode> action = null, StringComparison stringComparison = StringComparison.OrdinalIgnoreCase)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            if (TryGetPropertyValue(obj, propertyName, stringComparison, out JsonNode value))
            {
                action?.Invoke(value);

                if (value == null)
                {
                    return null;
                }
                return value.Deserialize(type, CreateSerializerOptions());
            }
            return null;
        }

        private static bool TryGetPropertyValue(JsonObject obj, string propertyName, StringComparison comparison, out JsonNode value)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }

            foreach (var property in obj)
            {
                if (string.Equals(property.Key, propertyName, comparison))
                {
                    value = property.Value;
                    return true;
                }
            }

            value = null;
            return false;
        }

        private static JsonSerializerOptions CreateSerializerOptions()
        {
            return new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }
    }

    /// <summary>
    /// Legacy static class name retained for source compatibility. New code should use
    /// <see cref="SystemTextJsonExtensions"/>.
    /// </summary>
    [Obsolete("Use SystemTextJsonExtensions with System.Text.Json.Nodes.JsonObject.")]
    public static class NewtonSoft
    {
#if !NET10_0_OR_GREATER
            /// <summary>
            /// Gets a value from a legacy Newtonsoft.Json object while preserving the v2.x binary signature.
            /// </summary>
        public static T TryGetValue<T>(this JObject obj, string propertyName, Action<JToken> action = null, StringComparison stringComparison = StringComparison.OrdinalIgnoreCase)
        {
            if (!obj.TryGetValue(propertyName, stringComparison, out var value))
            {
                return default;
            }

            action?.Invoke(value);
            return value == null
                ? default
                : value is JObject childObject
                    ? childObject.ToObject<T>()
                    : value.Value<T>();
        }
#endif

#if !NET10_0_OR_GREATER
        /// <summary>
        /// Gets a typed value from a legacy Newtonsoft.Json object while preserving the v2.x binary signature.
        /// </summary>
        public static object TryGetValue(this JObject obj, string propertyName, Type type, Action<JToken> action = null, StringComparison stringComparison = StringComparison.OrdinalIgnoreCase)
        {
            if (!obj.TryGetValue(propertyName, stringComparison, out var value))
            {
                return null;
            }

            action?.Invoke(value);
            return value?.ToObject(type);
        }
#endif

        /// <summary>
        /// Gets a value from a JSON object.
        /// </summary>
        public static T TryGetValue<T>(JsonObject obj, string propertyName, Action<JsonNode> action = null, StringComparison stringComparison = StringComparison.OrdinalIgnoreCase)
        {
            return SystemTextJsonExtensions.TryGetValue<T>(obj, propertyName, action, stringComparison);
        }

        /// <summary>
        /// Gets a value of a specified type from a JSON object.
        /// </summary>
        public static object TryGetValue(JsonObject obj, string propertyName, Type type, Action<JsonNode> action = null, StringComparison stringComparison = StringComparison.OrdinalIgnoreCase)
        {
            return SystemTextJsonExtensions.TryGetValue(obj, propertyName, type, action, stringComparison);
        }
    }
}
