using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace YsoCorp {
    namespace GameUtils {

        public sealed class AnalyticsLevelData {
            private readonly Dictionary<string, object> _values;

            public AnalyticsLevelData() {
                this._values = new Dictionary<string, object>();
            }

            public AnalyticsLevelData(object source) {
                if (source == null) {
                    throw new ArgumentNullException(nameof(source));
                }

                this._values = AnalyticsLevelDataBuilder.FromObject(source)._values;
            }

            private AnalyticsLevelData AddOrUpdateValue(string key, object value) {
                if (string.IsNullOrWhiteSpace(key)) {
                    throw new ArgumentException("The level data key cannot be empty or whitespace.");
                }

                this._values[key] = value;
                return this;
            }

            private static float NormalizeFloat(float value) {
                if (float.IsNaN(value) || float.IsInfinity(value)) {
                    throw new ArgumentException("Analytics float values must be finite.");
                }

                return (float)Math.Round(value, 3, MidpointRounding.AwayFromZero);
            }

            public AnalyticsLevelData AddOrUpdateInt(string key, int? value) => this.AddOrUpdateValue(key, value);

            public AnalyticsLevelData AddOrUpdateFloat(string key, float? value) => this.AddOrUpdateValue(key, value.HasValue ? (float?)NormalizeFloat(value.Value) : null);

            public AnalyticsLevelData AddOrUpdateString(string key, string value) {
                if (value != null && value.Length > 100) {
                    throw new ArgumentException($"The level data string value {key} cannot exceed 100 characters.");
                }

                return this.AddOrUpdateValue(key, value);
            }

            public AnalyticsLevelData AddOrUpdateBool(string key, bool? value) => this.AddOrUpdateValue(key, value);

            public AnalyticsLevelData AddOrUpdateIntArrayNullable(string key, int?[] value) =>
                this.AddOrUpdateValue(key, value == null ? null : (int?[])value.Clone());

            public AnalyticsLevelData AddOrUpdateIntArray(string key, int[] value) =>
                this.AddOrUpdateValue(key, value == null ? null : (int[])value.Clone());

            public AnalyticsLevelData AddOrUpdateFloatArrayNullable(string key, float?[] value) {
                if (value == null) {
                    return this.AddOrUpdateValue(key, null);
                }

                float?[] roundedValues = new float?[value.Length];
                for (int i = 0; i < value.Length; i++) {
                    roundedValues[i] = value[i].HasValue
                        ? (float?)NormalizeFloat(value[i].Value)
                        : null;
                }

                return this.AddOrUpdateValue(key, roundedValues);
            }

            public AnalyticsLevelData AddOrUpdateFloatArray(string key, float[] value) {
                if (value == null) {
                    return this.AddOrUpdateValue(key, null);
                }

                float[] roundedValues = new float[value.Length];
                for (int i = 0; i < value.Length; i++) {
                    roundedValues[i] = NormalizeFloat(value[i]);
                }

                return this.AddOrUpdateValue(key, roundedValues);
            }

            public AnalyticsLevelData AddOrUpdateStringArray(string key, string[] value) {
                if (value != null) {
                    for (int i = 0; i < value.Length; i++) {
                        if (value[i] != null && value[i].Length > 100) {
                            throw new ArgumentException($"The level data string values in {key} cannot exceed 100 characters.");
                        }
                    }
                }

                return this.AddOrUpdateValue(key, value == null ? null : (string[])value.Clone());
            }

            public AnalyticsLevelData AddOrUpdateBoolArrayNullable(string key, bool?[] value) =>
                this.AddOrUpdateValue(key, value == null ? null : (bool?[])value.Clone());

            public AnalyticsLevelData AddOrUpdateBoolArray(string key, bool[] value) =>
                this.AddOrUpdateValue(key, value == null ? null : (bool[])value.Clone());

            public AnalyticsLevelData AddOrUpdateObjectArray(string key, AnalyticsLevelData[] value) =>
                this.AddOrUpdateValue(key, value == null ? null : (AnalyticsLevelData[])value.Clone());

            public AnalyticsLevelData AddOrUpdateObject(string key, AnalyticsLevelData data) {
                return this.AddOrUpdateValue(key, data);
            }

            internal Dictionary<string, object> ToSerializableDictionary() {
                return this.ToSerializableDictionary(new HashSet<AnalyticsLevelData>());
            }

            private Dictionary<string, object> ToSerializableDictionary(HashSet<AnalyticsLevelData> objectPath) {
                if (!objectPath.Add(this)) {
                    throw new ArgumentException("Circular references are not supported in level data.");
                }

                Dictionary<string, object> result = new Dictionary<string, object>();

                try {
                    foreach (KeyValuePair<string, object> pair in this._values) {
                        result.Add(pair.Key, ToSerializableValue(pair.Value, objectPath));
                    }
                } finally {
                    objectPath.Remove(this);
                }

                return result;
            }

            private static object ToSerializableValue(object value, HashSet<AnalyticsLevelData> objectPath) {
                if (value is AnalyticsLevelData data) {
                    return data.ToSerializableDictionary(objectPath);
                }

                if (value is Array array) {
                    List<object> result = new List<object>(array.Length);
                    foreach (object item in array) {
                        result.Add(ToSerializableValue(item, objectPath));
                    }
                    return result;
                }

                return value;
            }

            private static class AnalyticsLevelDataBuilder {
                private static void ValidateTypeGraph(Type type, List<Type> typePath, HashSet<Type> validatedTypes) {
                    Type valueType = Nullable.GetUnderlyingType(type) ?? type;

                    if (IsSupportedValueType(valueType)) {
                        return;
                    }

                    if (valueType.IsArray) {
                        if (valueType.GetArrayRank() != 1) {
                            throw new ArgumentException("Only one-dimensional arrays are supported.");
                        }

                        ValidateTypeGraph(valueType.GetElementType(), typePath, validatedTypes);
                        return;
                    }

                    if (!IsObjectType(valueType)) {
                        throw new ArgumentException("Unsupported type: " + valueType.FullName);
                    }

                    if (typePath.Contains(valueType)) {
                        throw new ArgumentException("Recursive types are not supported: " + valueType.FullName);
                    }

                    if (validatedTypes.Contains(valueType)) {
                        return;
                    }

                    typePath.Add(valueType);

                    foreach (FieldInfo field in valueType.GetFields(BindingFlags.Instance | BindingFlags.Public)) {
                        ValidateTypeGraph(field.FieldType, typePath, validatedTypes);
                    }

                    foreach (PropertyInfo property in valueType.GetProperties(BindingFlags.Instance | BindingFlags.Public)) {
                        if (property.GetGetMethod() == null || property.GetIndexParameters().Length > 0) {
                            continue;
                        }

                        ValidateTypeGraph(property.PropertyType, typePath, validatedTypes);
                    }

                    typePath.RemoveAt(typePath.Count - 1);
                    validatedTypes.Add(valueType);
                }

                internal static AnalyticsLevelData FromObject(object source) {
                    Type sourceType = source.GetType();

                    if (IsSupportedValueType(sourceType) || !IsObjectType(sourceType)) {
                        throw new ArgumentException("Unsupported object type: " + sourceType.FullName);
                    }

                    HashSet<Type> validatedTypes = new HashSet<Type>();
                    ValidateTypeGraph(sourceType, new List<Type>(), validatedTypes);
                    return ConvertObject(source, validatedTypes, new List<Type>());
                }

                private static AnalyticsLevelData ConvertObject(object source, HashSet<Type> validatedTypes, List<Type> typePath) {
                    Type sourceType = source.GetType();
                    if (IsSupportedValueType(sourceType) || !IsObjectType(sourceType)) {
                        throw new ArgumentException("Unsupported object type: " + sourceType.FullName);
                    }

                    if (typePath.Contains(sourceType)) {
                        throw new ArgumentException("Recursive types are not supported: " + sourceType.FullName);
                    }

                    if (!validatedTypes.Contains(sourceType)) {
                        ValidateTypeGraph(sourceType, new List<Type>(), validatedTypes);
                    }

                    typePath.Add(sourceType);

                    AnalyticsLevelData result = new AnalyticsLevelData();

                    foreach (FieldInfo field in sourceType.GetFields(BindingFlags.Instance | BindingFlags.Public)) {
                        result.AddOrUpdateValue(field.Name, ConvertValue(field.GetValue(source), field.FieldType, validatedTypes, typePath));
                    }

                    foreach (PropertyInfo property in sourceType.GetProperties(BindingFlags.Instance | BindingFlags.Public)) {
                        if (property.GetGetMethod() == null || property.GetIndexParameters().Length > 0) {
                            continue;
                        }
                        result.AddOrUpdateValue(property.Name, ConvertValue(property.GetValue(source, null), property.PropertyType, validatedTypes, typePath));
                    }

                    typePath.RemoveAt(typePath.Count - 1);
                    return result;
                }

                private static object ConvertValue(object value, Type declaredType, HashSet<Type> validatedTypes, List<Type> typePath) {
                    if (value == null) {
                        if (declaredType.IsValueType && !IsNullableValueType(declaredType)) {
                            throw new ArgumentException("Null is not valid for type: " + declaredType.FullName);
                        }
                        return null;
                    }

                    Type valueType = Nullable.GetUnderlyingType(declaredType) ?? declaredType;
                    if (IsSupportedValueType(valueType)) {
                        return NormalizeValue(value, valueType);
                    }

                    if (valueType.IsArray) {
                        return ConvertArray((Array)value, valueType.GetElementType(), validatedTypes, typePath);
                    }

                    return ConvertObject(value, validatedTypes, typePath);
                }

                private static object[] ConvertArray(Array array, Type elementType, HashSet<Type> validatedTypes, List<Type> typePath) {
                    if (array.Rank != 1) {
                        throw new ArgumentException("Only one-dimensional arrays are supported.");
                    }

                    object[] result = new object[array.Length];
                    int lowerBound = array.GetLowerBound(0);
                    for (int i = 0; i < array.Length; i++) {
                        result[i] = ConvertValue(array.GetValue(lowerBound + i), elementType, validatedTypes, typePath);
                    }
                    return result;
                }

                private static object NormalizeValue(object value, Type type) {
                    if (type == typeof(string)) {
                        string stringValue = (string)value;
                        if (stringValue != null && stringValue.Length > 100) {
                            throw new ArgumentException("The string value cannot exceed 100 characters.");
                        }
                        return stringValue;
                    }

                    if (type == typeof(float)) {
                        return AnalyticsLevelData.NormalizeFloat((float)value);
                    }

                    if (type == typeof(int) || type == typeof(bool)) {
                        return value;
                    }

                    throw new ArgumentException("Unsupported value type: " + type.FullName);
                }

                private static bool IsSupportedValueType(Type type) {
                    return type == typeof(int)
                        || type == typeof(float)
                        || type == typeof(bool)
                        || type == typeof(string);
                }

                private static bool IsObjectType(Type type) {
                    return !type.IsArray
                        && type != typeof(object)
                        && !type.IsPrimitive
                        && type != typeof(decimal)
                        && !typeof(IEnumerable).IsAssignableFrom(type)
                        && (type.IsClass || (type.IsValueType && !type.IsEnum));
                }

                private static bool IsNullableValueType(Type type) {
                    return Nullable.GetUnderlyingType(type) != null;
                }
            }

        }
    }
}
